using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Окно_входа
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Net.Sockets;
    using System.Text;
    using System.Threading;

    public class Client 
    {

        public static Client sc;
        public string serverIP = "127.0.0.1";
        public int serverPort = 6854;

        private TcpClient client;
        private NetworkStream stream;
        private Thread receiveThread;
        private bool isConnected = false;

        // Буферы для записи
        private byte[] sendBuffer = new byte[4096];
        private int writePos = 0;
        private byte[] memoryBuffer = new byte[4096];
        private int memoryCount = 0;
        private byte[] activePacketBuffer;
        private int readPos = 0;
        private Queue<byte[]> packetQueue = new Queue<byte[]>();
        private readonly object queueLock = new object();
        public string clientId;

        private Thread thread;

        public FormRegister mainForm;

        private void Awake()
        {
            sc = this;
        }

        public void Start()
        {
            thread = new Thread(Update);
            thread.IsBackground = true;
            thread.Start();
            ConnectToServer();
        }

        

        public void ConnectToServer()
        {
            try
            {
                client = new TcpClient(serverIP, serverPort);
                client.NoDelay = true;
                stream = client.GetStream();
                isConnected = true;
                receiveThread = new Thread(ListenServer);
                receiveThread.IsBackground = true;
                receiveThread.Start();

              
                send_connection("s");
            }
            catch (Exception ex)
            {
              
            }

        }

       
        private void ListenServer()
        {
            byte[] rawBuffer = new byte[1024];
            while (isConnected)
            {
                try
                {
                    int bytesRead = stream.Read(rawBuffer, 0, rawBuffer.Length);
                    if (bytesRead <= 0)
                    {
                        Disconnect();
                        break;
                    }
                    if (memoryCount + bytesRead > memoryBuffer.Length)
                    {
                        Array.Resize(ref memoryBuffer, memoryBuffer.Length * 2);
                    }
                    Buffer.BlockCopy(rawBuffer, 0, memoryBuffer, memoryCount, bytesRead);
                    memoryCount += bytesRead;

                    ParseIncomingStream();
                }
                catch
                {
                    Disconnect();
                    break;
                }
            }

        }

        private void ParseIncomingStream()
        {
            while (true)
            {
                // Если не долетел даже заголовок размера пакета — выходим и ждем данные
                if (memoryCount < 4) return;
                int packetSize = BitConverter.ToInt32(memoryBuffer, 0);

                // Валидация размера для защиты от мусора в сети
                if (packetSize <= 4 || packetSize > 65535)
                {
                    
                    Disconnect();
                    return;
                }

                // Если пакет целиком еще не получен — выходим и ждем следующего Read
                if (memoryCount < packetSize) return;

                // Вырезаем ровно ОДИН целый пакет
                byte[] completePacket = new byte[packetSize];
                Buffer.BlockCopy(memoryBuffer, 0, completePacket, 0, packetSize);

                // Сдвигаем оставшийся хвост данных в начало буфера
                int remainingBytes = memoryCount - packetSize;
                if (remainingBytes > 0)
                {
                    Buffer.BlockCopy(memoryBuffer, packetSize, memoryBuffer, 0, remainingBytes);
                }
                memoryCount = remainingBytes;

                lock (queueLock)
                {
                    packetQueue.Enqueue(completePacket);
                }
            }

        }

        private void Update()
        {
            lock (queueLock)
            {
                while (packetQueue.Count > 0)
                {
                    byte[] completePacket = packetQueue.Dequeue();
                    ProcessPacket(completePacket);
                }
            }
        }

        private void ProcessPacket(byte[] buffer)
        {
            activePacketBuffer = buffer;
            readPos = 4; 
            byte packetId = (byte)READ_BYTE();

            switch (packetId)
            {
                case 0:
                    recv_connection_response();
                    break;
                default:
                
                    break;
            }

        }


        public void send_connection(string authKey)
        {
            BEGIN_WRITE();
            WRITE_BYTE(0);
            WRITE_STRING(authKey);
            END_WRITE();
        }
        public void send_message(string otherClient, string message)
        {
            BEGIN_WRITE();
            WRITE_BYTE(1);
            WRITE_STRING(otherClient);
            WRITE_STRING(message);
            END_WRITE();
        }

        private void BEGIN_WRITE()
        {
            writePos = 4;
        }

        private void WRITE_BYTE(byte value)
        {
            sendBuffer[writePos] = value;
            writePos += 1;
        }

        private void WRITE_LONG(int value)
        {
            byte[] bytes = BitConverter.GetBytes(value);
            Buffer.BlockCopy(bytes, 0, sendBuffer, writePos, 4);
            writePos += 4;
        }

        private void WRITE_FLOAT(float value)
        {
            byte[] bytes = BitConverter.GetBytes(value);
            Buffer.BlockCopy(bytes, 0, sendBuffer, writePos, 4);
            writePos += 4;
        }

        private void WRITE_STRING(string value)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(value);
            WRITE_LONG(bytes.Length);
            Buffer.BlockCopy(bytes, 0, sendBuffer, writePos, bytes.Length);
            writePos += bytes.Length;
        }

        private void END_WRITE()
        {
            byte[] lengthBytes = BitConverter.GetBytes(writePos);
            Buffer.BlockCopy(lengthBytes, 0, sendBuffer, 0, 4);
            if (isConnected && stream != null)
            {
                try
                {
                    stream.Write(sendBuffer, 0, writePos);
                    stream.Flush();
                }
                catch (Exception ex)
                {
                  
                }
            }

        }

        private int READ_BYTE()
        {
            if (readPos >= activePacketBuffer.Length) return 0;
            int result = activePacketBuffer[readPos];
            readPos += 1;
            return result;
        }

        private int READ_LONG()
        {
            if (readPos + 4 > activePacketBuffer.Length) return 0;
            int result = BitConverter.ToInt32(activePacketBuffer, readPos);
            readPos += 4;
            return result;
        }

        private float READ_FLOAT()
        {
            if (readPos + 4 > activePacketBuffer.Length) return 0f;
            float result = BitConverter.ToSingle(activePacketBuffer, readPos);
            readPos += 4;
            return result;
        }

        private string READ_STRING()
        {
            int length = READ_LONG();
            if (length <= 0 || readPos + length > activePacketBuffer.Length) return string.Empty;
            string result = Encoding.UTF8.GetString(activePacketBuffer, readPos, length);
            readPos += length;
            return result;
        }
        private void recv_connection_response()
        {
            clientId = READ_STRING();
            Form2 chatForm = new Form2();
            chatForm.Show();
           
        }

        
        private void Disconnect()
        {
            if (!isConnected) return;
            isConnected = false;
            if (stream != null) stream.Close();
            if (client != null) client.Close();
       
        }

        private void OnApplicationQuit()
        {
            Disconnect();
        }

    }
}

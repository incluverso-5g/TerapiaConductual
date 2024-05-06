using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Threading;

public class TCPServer : MonoBehaviour
{
    public string Server_ip = "127.0.0.1";
    public int localPort = 3001;
    TcpListener server = null;
    TcpClient client = null;
    NetworkStream stream = null;
    Thread thread;
    public GameObject UriObject;
    private CubeTest referenceUri;

    private void Start()
    {
        referenceUri = UriObject.GetComponent<CubeTest>();
        Server_ip = UriObject.GetComponent<CubeTest>().hmd_ip;
        Debug.Log("Server ip is: " + Server_ip);
        thread = new Thread(new ThreadStart(SetupServer));
        thread.Start();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SendMessageToClient("Hello");
        }
    }

    private void SetupServer()
    {
        try
        {
            IPAddress localAddr = IPAddress.Parse(Server_ip);
            server = new TcpListener(localAddr, localPort);
            server.Start();

            byte[] buffer = new byte[1024];
            string data = null;

            while (true)
            {
                Debug.Log("Waiting for connection...");
                client = server.AcceptTcpClient();
                Debug.Log("Connected!");

                data = null;
                stream = client.GetStream();

                int i;

                while ((i = stream.Read(buffer, 0, buffer.Length)) != 0)
                {
                    data = Encoding.UTF8.GetString(buffer, 0, i);
                    Debug.Log("Received: " + data);
                    while(referenceUri.newUri == "processing"){
                        //new WaitForSeconds(0.2f);
                        Debug.Log("Processing last command, please wait");
                    }
                    
                    referenceUri.newUri = data;
                    Debug.Log("Reference uri at TCP Server: " + referenceUri.newUri);
                    //string response = "Server response: " + data.ToString();
                    //SendMessageToClient(message: response);
                }
                client.Close();
            }
        }
        catch (SocketException e)
        {
            Debug.Log("SocketException: " + e);
        }
        finally
        {
            server.Stop();
        }
    }

    private void OnApplicationQuit()
    {
        stream.Close();
        client.Close();
        server.Stop();
        thread.Abort();
    }

    public void SendMessageToClient(string message)
    {
        byte[] msg = Encoding.UTF8.GetBytes(message);
        stream.Write(msg, 0, msg.Length);
        Debug.Log("Sent: " + message);
    }
}

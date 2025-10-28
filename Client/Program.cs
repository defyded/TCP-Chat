
using Client;

class Programm
{
    public static async Task Main(string[] args)
    {
        ClientTCP client = new ClientTCP("127.0.0.1", 8080);
        await client.ClientStart();
    }
}
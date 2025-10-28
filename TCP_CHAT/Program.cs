using TCP_CHAT;

class Programm
{
    public static async Task Main(string[] args)
    {
        Server server = new Server(8080);
        await server.ServerStart();
    }
}
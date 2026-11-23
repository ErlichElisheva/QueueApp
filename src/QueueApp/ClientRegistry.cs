namespace QueueApp;

public class ClientRegistry
{
    private Client[] clients;
    private int count;

    public ClientRegistry(int capacity)
    {
        clients = new Client[capacity];
        count = 0;
    }

    public void AddClient(Client client)
    {
        clients[count] = client;
        count++;
    }

    public int GetCount()
    {
        return count;
    }

    public Client GetClientAt(int index)
    {
        return clients[index];
    }

    public Client FindById(int id)
    {
        for (int i = 0; i < count; i++)
        {
            if (clients[i].GetId() == id)
            {
                return clients[i];
            }
        }
        return null;
    }
}

namespace SistemaDeEstacionamento.Utils;

public class TerminalUtils
{
    public static void Write(String data, Boolean clear=false)
    {
        if (clear)
        {
            ClearTerminal();
        }
        Console.WriteLine(data);
    }

    public static String Read(String? data = null, Boolean clear=false )
    {   
        if(data!= null)
        {
            Write(data);
        }
        String result = Console.ReadLine() ?? "";
        if (clear)
        {
            ClearTerminal();
        }
        return result;
    }

    public static T ReadData<T>(Func<String, T> parser, String? data = null, Boolean clear = false)
    {
        String resultString = Read(data, clear);
        return parser(resultString);
    }
    
    private static void ClearTerminal()
    {
        try
        {
            Console.Clear();
        }
        catch (Exception ex)
        {

        }

    }
}
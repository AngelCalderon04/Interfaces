
public interface Imensajero
{
    void EnviarMensaje(string mensaje); //metodo, 
}

public class Emailsender : Imensajero //Declaramos la clase 
{ 
    public void EnviarMensaje(string mensaje) 
    {
        Console.WriteLine($"Enviar email: {mensaje}"); 
    }
}


//Clase para enviar mensaje 

public class Smssender : Imensajero 

{
    public void EnviarMensaje(string mensaje)
    {
        Console.WriteLine($"Enviando SMS : {mensaje}");
    }

}

class program   
{
    public static void Main(String[] args)
    { 
      Imensajero emailServicio = new Emailsender(); 
        Imensajero smsServicio = new Smssender();

        Console.WriteLine("Prueba de servicio de mensajeria "); //titulo no afecta en nada

        emailServicio.EnviarMensaje("Hola, Este es un mensaje por correo"); //trae metodo enviar mensjae 
        smsServicio.EnviarMensaje("Recordatorio: La reunion es manana");// invoca smsservicio 

        Console.WriteLine("\n Mensajeros en lista------");

        List<Imensajero> ListMensajeros = new List<Imensajero> //

        {
         new Emailsender(),
         new Smssender(),
        };

        foreach (var mensajero in  ListMensajeros)
        {
            mensajero.EnviarMensaje("Este es un mensaje generico para todos");
        }

    
    }
}
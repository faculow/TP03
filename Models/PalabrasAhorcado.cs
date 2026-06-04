namespace TP03.Models;

public class PalabrasAhorcado{
    private List<string> palabras;
    private int x;

    public PalabrasAhorcado(){
        palabras = new List<string>();
        palabras.Add("MURCIELAGO");
        palabras.Add("MARADONA");
        palabras.Add("COLAPINTO");
        palabras.Add("ENSALADA");
        palabras.Add("ABECEDARIO");
        palabras.Add("MATEMATICA");
        palabras.Add("COMPONENTE");
        palabras.Add("GUITARRA");
        palabras.Add("INTRODUCCION");
        palabras.Add("RESPLANDOR");
        x = this.x;
    }

    public string ObtenerPalabra(){
        Random aleatorio = new Random();
        x = aleatorio.Next(0,9);
        return palabras[x];
    }
}
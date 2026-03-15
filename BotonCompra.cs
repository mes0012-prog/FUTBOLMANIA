using UnityEngine;

/**
 * PROMPT UTILIZADO:
 * "Genera un script de Unity en C# para abrir una URL al tocar un objeto 3D en Realidad Aumentada. 
 * El código debe estar completamente comentado explicando cada línea para una entrega de clase."
 */

public class BotonCompra : MonoBehaviour {
    
    // Declaramos una variable pública para la URL. 
    // Al ser pública, podemos cambiar la dirección desde el Inspector de Unity sin tocar el código.
    [Header("Configuración de la Tienda")]
    public string urlCompra = "https://tu-tienda-futbolmania.com/camisetas.html";

    /**
     * OnMouseDown es un método predefinido de Unity que se ejecuta 
     * automáticamente cuando el usuario hace clic o toca (en móviles) 
     * un objeto que tiene un componente 'Collider' (física).
     */
    void OnMouseDown() {
        // Application.OpenURL es la función que lanza el navegador del dispositivo
        // y carga la dirección web que le pasamos por parámetro.
        Application.OpenURL(urlCompra);
        
        // Debug.Log imprime un mensaje en la consola de Unity. 
        // Es muy útil para saber si el script está funcionando cuando probamos.
        Debug.Log("Redirigiendo al Ecommerce: " + urlCompra);
    }
}

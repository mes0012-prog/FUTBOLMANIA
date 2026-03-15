using UnityEngine;

// Este script permite que al tocar el modelo 3D en el móvil, se abra la web de compra.
public class BotonCompra : MonoBehaviour {
    
    // URL de la página de producto en tu ecommerce
    public string urlCompra = "https://tu-tienda-futbolmania.com/camisetas.html";

    // OnMouseDown se activa cuando el usuario toca el objeto con un Collider.
    void OnMouseDown() {
        // Abre el navegador predeterminado del móvil con la URL indicada
        Application.OpenURL(urlCompra);
        
        // Mensaje en la consola de Unity para depuración
        Debug.Log("Redirigiendo al Ecommerce: " + urlCompra);
    }
}

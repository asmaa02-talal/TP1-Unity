using UnityEngine;

public class ClickableObject : MonoBehaviour
{
    public DataLogger logger; // 🔥 AJOUTE CETTE LIGNE

    void OnMouseDown()
    {
        GetComponent<Renderer>().material.color = Random.ColorHSV();

        if (logger != null)
        {
            logger.RegisterClick(gameObject.name);
        }

        Debug.Log("Objet cliqué : " + gameObject.name);
    }
}
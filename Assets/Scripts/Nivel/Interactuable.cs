using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Algo con lo que Lumi puede interactuar con la tecla E. Cuando Lumi está cerca, aparece el aviso "E" encima.
/// </summary>
public abstract class Interactuable : MonoBehaviour
{
    public static readonly List<Interactuable> Todos = new List<Interactuable>();
    public GameObject aviso;

    public abstract bool PuedeInteractuar { get; }
    public abstract void Interactuar(ControlLumi lumi);

    protected virtual void OnEnable() => Todos.Add(this);
    protected virtual void OnDisable() => Todos.Remove(this);
    protected virtual void Start() => MostrarAviso(false);

    public void MostrarAviso(bool mostrar)
    {
        if (aviso != null) aviso.SetActive(mostrar && PuedeInteractuar);
    }
}

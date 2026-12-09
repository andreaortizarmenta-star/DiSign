namespace DiSign.ViewModels;

public class AboutViewModel : BaseViewModel
{
    public string AppName { get; set; } = "DiSign";

    public string Title { get; set; } = "Acerca de DiSign";

    public string Description { get; set; } =
        "DiSign es una aplicación educativa que permite consultar imágenes de señas, explorar el abecedario y practicar mediante tarjetas interactivas.";

    public string Features { get; set; } =
        "Diccionario, búsqueda, categorías, favoritos, flashcards y seguimiento del progreso.";

    public string Version { get; set; } = "Versión 1.0";

    public AboutViewModel()
    {
    }
}
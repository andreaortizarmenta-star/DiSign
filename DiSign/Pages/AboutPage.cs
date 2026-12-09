using DiSign.Services;

namespace DiSign;

public class AboutPage : ContentPage
{
    public AboutPage()
    {
        Title = "Acerca de DiSign";

        BackgroundColor = Ui.Background;

        var content = Ui.PageStack(20);

        content.Children.Add(
            Ui.Heading("Acerca de DiSign", 28)
        );

        content.Children.Add(
            Ui.Card(new VerticalStackLayout
            {
                Spacing = 10,

                Children =
                {
                    Ui.Heading("¿Qué es DiSign?", 20),

                    Ui.Body(
                        "DiSign es una aplicación educativa que permite consultar imágenes de señas, explorar el abecedario y practicar mediante tarjetas interactivas."
                    )
                }
            })
        );

        content.Children.Add(
            Ui.Card(new VerticalStackLayout
            {
                Spacing = 10,

                Children =
                {
                    Ui.Heading("Funciones principales", 20),

                    Ui.Body(
                        "Diccionario, búsqueda, categorías, favoritos, flashcards y seguimiento del progreso."
                    )
                }
            })
        );

        content.Children.Add(
            Ui.Subheading("DiSign - Versión 1.0")
        );

        Content = new ScrollView
        {
            Content = content
        };
    }
}
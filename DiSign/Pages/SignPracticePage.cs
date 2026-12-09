/*using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Views;
using DiSign.Models;
using Microsoft.Maui.Controls.Shapes;
using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;

namespace DiSign;

public class SignPracticePage : ContentPage
{
    private readonly CameraView _camera;
    private readonly Button _captureButton;
    private readonly Label _statusLabel;
    private readonly Image _capturedImage;

    private bool _cameraStarted;
    private bool _cameraStarting;
    private bool _isCapturing;

    public SignPracticePage(DictionaryEntry entry)
    {
        if (entry == null)
            throw new ArgumentNullException(nameof(entry));

        Title = "Intentar seña";
        BackgroundColor = Color.FromArgb("#F5F7FB");

        // Vista de la cámara
        _camera = new CameraView
        {
            HeightRequest = 350,
            HorizontalOptions = LayoutOptions.Fill,
            VerticalOptions = LayoutOptions.Fill
        };

        // Estado de la cámara
        _statusLabel = new Label
        {
            Text = "Preparando cámara...",
            FontSize = 14,
            TextColor = Color.FromArgb("#555555"),
            HorizontalTextAlignment = TextAlignment.Center
        };

        // Botón para tomar fotografía
        _captureButton = new Button
        {
            Text = "Tomar fotografía",
            FontSize = 16,
            FontAttributes = FontAttributes.Bold,
            TextColor = Colors.White,
            BackgroundColor = Color.FromArgb("#1E62D0"),
            CornerRadius = 14,
            HeightRequest = 52,
            IsEnabled = false
        };

        _captureButton.Clicked += OnCaptureClicked;

        // Imagen capturada
        _capturedImage = new Image
        {
            HeightRequest = 250,
            Aspect = Aspect.AspectFit,
            IsVisible = false
        };

        // Título
        Label titleLabel = new Label
        {
            Text = "Practica la seña",
            FontSize = 25,
            FontAttributes = FontAttributes.Bold,
            TextColor = Color.FromArgb("#183153"),
            HorizontalTextAlignment = TextAlignment.Center
        };

        // Instrucciones
        Label instructionLabel = new Label
        {
            Text = "Colócate frente a la cámara y realiza la seña que estás practicando.",
            FontSize = 14,
            TextColor = Color.FromArgb("#555555"),
            HorizontalTextAlignment = TextAlignment.Center
        };

        // Marco de la cámara
        Border cameraBorder = new Border
        {
            Stroke = Color.FromArgb("#D9E2F0"),
            StrokeThickness = 1,
            BackgroundColor = Colors.Black,
            Padding = 0,
            StrokeShape = new RoundRectangle
            {
                CornerRadius = 18
            },
            Content = _camera
        };

        // Aviso sobre la evaluación
        Label evaluationLabel = new Label
        {
            Text = "La fotografía se podrá visualizar, pero todavía no se realiza una evaluación automática de la seña.",
            FontSize = 12,
            TextColor = Color.FromArgb("#777777"),
            HorizontalTextAlignment = TextAlignment.Center
        };

        // Botón para regresar
        Button backButton = new Button
        {
            Text = "Volver",
            FontSize = 15,
            TextColor = Color.FromArgb("#1E62D0"),
            BackgroundColor = Colors.Transparent,
            HeightRequest = 45
        };

        backButton.Clicked += async (sender, args) =>
        {
            await Navigation.PopAsync();
        };

        // Contenedor principal
        VerticalStackLayout contentLayout = new VerticalStackLayout
        {
            Padding = new Thickness(20),
            Spacing = 15,

            Children =
            {
                titleLabel,
                instructionLabel,
                cameraBorder,
                _statusLabel,
                _captureButton,
                _capturedImage,
                evaluationLabel,
                backButton
            }
        };

        Content = new ScrollView
        {
            Content = contentLayout
        };
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (!_cameraStarted && !_cameraStarting)
        {
            _ = StartCameraAsync();
        }
    }

    private async Task StartCameraAsync()
    {
        if (_cameraStarting || _cameraStarted)
            return;

        try
        {
            _cameraStarting = true;

            _statusLabel.Text = "Solicitando permiso para utilizar la cámara...";

            // Comprobar permiso
            PermissionStatus permission =
                await Permissions.CheckStatusAsync<Permissions.Camera>();

            // Solicitar permiso si no está concedido
            if (permission != PermissionStatus.Granted)
            {
                permission =
                    await Permissions.RequestAsync<Permissions.Camera>();
            }

            if (permission != PermissionStatus.Granted)
            {
                _statusLabel.Text = "No se concedió permiso para utilizar la cámara.";

                await DisplayAlertAsync(
                    "Permiso necesario",
                    "Debes permitir el acceso a la cámara para utilizar esta función.",
                    "Aceptar"
                );

                return;
            }

            _statusLabel.Text = "Buscando cámaras disponibles...";

            // Obtener cámaras disponibles
            var cameras = await _camera.GetAvailableCameras(
                CancellationToken.None
            );

            if (cameras.Count == 0)
            {
                _statusLabel.Text = "No se encontró ninguna cámara.";

                await DisplayAlertAsync(
                    "Cámara no disponible",
                    "No se encontró una cámara en este dispositivo.",
                    "Aceptar"
                );

                return;
            }

            // Buscar cámara frontal
            var frontCamera = cameras.FirstOrDefault(
                camera => camera.Position == CameraPosition.Front
            );

            if (frontCamera != null)
            {
                _camera.SelectedCamera = frontCamera;

                _statusLabel.Text = "Cámara frontal encontrada.";
            }
            else
            {
                // Utilizar la primera cámara disponible
                _camera.SelectedCamera = cameras[0];

                _statusLabel.Text =
                    "No se encontró cámara frontal. Se utilizará otra cámara disponible.";
            }

            // Iniciar vista previa
            await _camera.StartCameraPreview(CancellationToken.None);

            _cameraStarted = true;

            _captureButton.IsEnabled = true;

            _statusLabel.Text = "Cámara activada. Ya puedes realizar tu seña.";
            _statusLabel.TextColor = Color.FromArgb("#218838");
        }
        catch (Exception ex)
        {
            _statusLabel.Text = "No se pudo iniciar la cámara.";

            await DisplayAlertAsync(
                "Error de cámara",
                ex.Message,
                "Aceptar"
            );
        }
        finally
        {
            _cameraStarting = false;
        }
    }

    private async void OnCaptureClicked(object? sender, EventArgs e)
    {
        if (!_cameraStarted || _isCapturing)
            return;

        try
        {
            _isCapturing = true;

            _captureButton.IsEnabled = false;
            _statusLabel.Text = "Capturando fotografía...";

            // Tomar fotografía
            using Stream cameraStream =
                await _camera.CaptureImage(CancellationToken.None);

            // Copiar imagen a memoria
            using MemoryStream memory = new MemoryStream();

            await cameraStream.CopyToAsync(memory);

            byte[] imageBytes = memory.ToArray();

            // Mostrar fotografía
            _capturedImage.Source = ImageSource.FromStream(
                () => new MemoryStream(imageBytes)
            );

            _capturedImage.IsVisible = true;

            _statusLabel.Text =
                "Fotografía capturada correctamente.";

            _statusLabel.TextColor =
                Color.FromArgb("#218838");
        }
        catch (Exception ex)
        {
            _statusLabel.Text = "No se pudo capturar la fotografía.";

            await DisplayAlertAsync(
                "Error al capturar",
                ex.Message,
                "Aceptar"
            );
        }
        finally
        {
            _isCapturing = false;

            _captureButton.IsEnabled = _cameraStarted;
        }
    }

    protected override void OnDisappearing()
    {
        // Detener cámara al salir de esta página
        if (_cameraStarted)
        {
            try
            {
                _camera.StopCameraPreview();
            }
            catch
            {
                // Evitar errores al cerrar la cámara
            }

            _cameraStarted = false;
        }

        base.OnDisappearing();
    }
}*/
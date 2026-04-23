using System;
using System.Text.RegularExpressions;
using Microsoft.Maui.Controls;

namespace Semana3.views
{
    public partial class RegistroPage : ContentPage
    {
        public RegistroPage()
        {
            InitializeComponent();
        }

        async void OnEnviarClicked(object sender, EventArgs e)
        {
            if (pickerTipoId.SelectedItem == null ||
                string.IsNullOrWhiteSpace(entryNumeroId.Text) ||
                string.IsNullOrWhiteSpace(entryApellidoPaterno.Text) ||
                string.IsNullOrWhiteSpace(entryApellidoMaterno.Text) ||
                string.IsNullOrWhiteSpace(entryNombres.Text) ||
                string.IsNullOrWhiteSpace(entryTelefono.Text) ||
                string.IsNullOrWhiteSpace(entryCorreo.Text) ||
                string.IsNullOrWhiteSpace(entryConfirmarCorreo.Text) ||
                pickerCarrera.SelectedItem == null ||
                pickerModalidad.SelectedItem == null ||
                pickerCampus.SelectedItem == null)
            {
                await DisplayAlert("Faltan datos", "Por favor, rellena todos los campos.", "Aceptar");
                return;
            }

            if (!Regex.IsMatch(entryCorreo.Text ?? string.Empty, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                await DisplayAlert("Correo no válido", "Introduce un correo electrónico válido.", "Aceptar");
                return;
            }

            if (entryCorreo.Text != entryConfirmarCorreo.Text)
            {
                await DisplayAlert("Correos diferentes", "El correo y su confirmación no coinciden.", "Aceptar");
                return;
            }

            var registro = new
            {
                TipoId = pickerTipoId.SelectedItem.ToString(),
                NumeroId = entryNumeroId.Text,
                Apellidos = $"{entryApellidoPaterno.Text} {entryApellidoMaterno.Text}",
                Nombres = entryNombres.Text,
                Telefono = entryTelefono.Text,
                Correo = entryCorreo.Text,
                Carrera = pickerCarrera.SelectedItem.ToString(),
                Modalidad = pickerModalidad.SelectedItem.ToString(),
                Campus = pickerCampus.SelectedItem.ToString()
            };

            await DisplayAlert(
                "Inscripción exitosa",
                $"¡Gracias, {registro.Nombres}! Tu solicitud se guardó correctamente.",
                "Aceptar");

            LimpiarFormulario();
        }

        void LimpiarFormulario()
        {
            pickerTipoId.SelectedItem = null;
            entryNumeroId.Text = string.Empty;
            entryApellidoPaterno.Text = string.Empty;
            entryApellidoMaterno.Text = string.Empty;
            entryNombres.Text = string.Empty;
            entryTelefono.Text = string.Empty;
            entryCorreo.Text = string.Empty;
            entryConfirmarCorreo.Text = string.Empty;
            pickerCarrera.SelectedItem = null;
            pickerModalidad.SelectedItem = null;
            pickerCampus.SelectedItem = null;
        }
    }
}
using System.Collections.ObjectModel;
using Databinding.coleccion.models;

namespace Databinding.coleccion.views;

public partial class MainPage 
{
    public ObservableCollection<OrigenDePaquete> Origenes { get; }
    public MainPage()
    {
        InitializeComponent();
        OrigenDePaquete? origenSelecionado = null;

        Origenes = new ObservableCollection<OrigenDePaquete>();
        CargarDatos();
        OrigenesListView.ItemsSource = Origenes;
        if (Origenes.Count > 0)
        {
            origenSelecionado = Origenes[0];
        }
        BindingContext = this;
        //OrigenesListView.ItemsSource = _Origenes;
        //OrigenesListView.SelectedItem = origenSelecionado;
    }
    private void CargarDatos()
    {
        Origenes.Add(new OrigenDePaquete
        {
            Nombre = "nuget.org",
            Origen = "htttps://api.nuget.org/v3/index.json",
            Estahabilitado = false

        });
        Origenes.Add(new OrigenDePaquete
        {
            Nombre = "Microsoft Visual Studio Offline Packages",
            Origen = @"C:\Program Files(x86)\Microsoft SDKs\NugetPackages",
            Estahabilitado = false

        });
    }

    private void OnAgregarButtonCliked(object sender, EventArgs e)
    {
        var origen = new OrigenDePaquete
        {
            Nombre = "Origen del paquete",
            Origen = "Url o Ruta",
            Estahabilitado = false

        };
        Origenes.Add(origen);
        //OrigenesListView.ItemsSource = null;
        //OrigenesListView.ItemsSource = _Origenes;
        //OrigenesListView.SelectedItem = origen;

    }
    private void OnDelateButtonCliked(object sender, EventArgs e)
    {
        OrigenDePaquete Seleccionado = null;
        //(OrigenDePaquete)OrigenesListView.SelectedItem;

        if (Seleccionado != null)
        {
            var indice = Origenes.IndexOf(Seleccionado);
            OrigenDePaquete? Nuevoselecionado;
            if (Origenes.Count > 1)
            {
                //Hay mas de un elemento
                if (indice < Origenes.Count - 1)
                {
                    // el elemento seleccionado no es el ultimo
                    Nuevoselecionado = Origenes[indice + 1];
                }
                else
                {
                    //el elemento seleccionado es el ultimo
                    Nuevoselecionado = Origenes[indice - 1];
                }

            }
            else
            {
                //solo hay un elemento
                Nuevoselecionado = null;
            }
            Origenes.Remove(Seleccionado);
            //    OrigenesListView.ItemsSource = null;
            //    OrigenesListView.ItemsSource = _Origenes;
            //OrigenesListView.SelectedItem = Nuevoselecionado;
        }
    }
    private void OrigenesListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        //OrigenDePaquete origenselecionado = (OrigenDePaquete) OrigenesListView.SelectedItem;
        //if (origenselecionado != null)
        //{
        //    NombreEntry.Text = origenselecionado.Nombre;
        //    OrigenEntry.Text = origenselecionado.Origen;
        //}
        //else
        //{
        //    NombreEntry.Text = string.Empty;
        //    OrigenEntry.Text = string.Empty;
        //}
    }

    private void OnActualizarButton_Cliked(object sender, EventArgs e)
    {
        //OrigenDePaquete? origenselecionado = 
        //    OrigenesListView.SelectedItem as OrigenDePaquete;
        //if (origenselecionado != null)
        //{
        //    origenselecionado.Nombre = NombreEntry.Text;
        //    origenselecionado.Origen = OrigenEntry.Text;
        //    OrigenesListView.ItemsSource = null;
        //    OrigenesListView.ItemsSource = _Origenes;
        //    OrigenesListView.SelectedItem = origenselecionado;

        //}
    }
}
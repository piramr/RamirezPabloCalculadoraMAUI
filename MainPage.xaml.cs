
using System;
using System.Globalization;
using System.Text;

#if WINDOWS
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Input;
using Windows.System;
#endif

namespace RamirezPabloCalculadoraMAUI
{
    public partial class MainPage : ContentPage
    {
        double primerNumero = 0;
        string operacion = "";
        string textoNumero = "0";

        bool nuevoNumero = true;
        bool resultadoMostrado = false;
        bool hayError = false;

#if WINDOWS
        private UIElement? vistaTeclado;
#endif

        public MainPage()
        {
            InitializeComponent();
            MostrarNumero();
        }

        protected override void OnHandlerChanged()
        {
            base.OnHandlerChanged();

#if WINDOWS
            if (vistaTeclado != null)
            {
                vistaTeclado.PreviewKeyDown -= TecladoWindows;
                vistaTeclado = null;
            }

            if (Handler?.PlatformView is UIElement vista)
            {
                vistaTeclado = vista;
                vistaTeclado.PreviewKeyDown += TecladoWindows;
            }
#endif
        }

#if WINDOWS
        private void TecladoWindows(
            object sender,
            KeyRoutedEventArgs e)
        {
            var tecla = e.Key;
            bool reconocida = true;

            if (tecla >= VirtualKey.Number0 &&
                tecla <= VirtualKey.Number9)
            {
                int numero =
                    (int)tecla - (int)VirtualKey.Number0;

                IngresarNumero(numero.ToString());
            }
            else if (tecla >= VirtualKey.NumberPad0 &&
                     tecla <= VirtualKey.NumberPad9)
            {
                int numero =
                    (int)tecla - (int)VirtualKey.NumberPad0;

                IngresarNumero(numero.ToString());
            }
            else
            {
                switch (tecla)
                {
                    case VirtualKey.Add:
                        IngresarOperacion("+");
                        break;

                    case VirtualKey.Subtract:
                        IngresarOperacion("−");
                        break;

                    case VirtualKey.Multiply:
                        IngresarOperacion("×");
                        break;

                    case VirtualKey.Divide:
                        IngresarOperacion("÷");
                        break;

                    case VirtualKey.Decimal:
                        IngresarDecimal();
                        break;

                    case VirtualKey.Enter:
                        CalcularIgual();
                        break;

                    case VirtualKey.Back:
                        BorrarUltimo();
                        break;

                    case VirtualKey.Escape:
                    case VirtualKey.Delete:
                        LimpiarTodo();
                        break;

                    default:
                        switch ((int)tecla)
                        {
                            case 187:
                                IngresarOperacion("+");
                                break;

                            case 189:
                                IngresarOperacion("−");
                                break;

                            case 191:
                                IngresarOperacion("÷");
                                break;

                            case 190:
                            case 188:
                                IngresarDecimal();
                                break;

                            default:
                                reconocida = false;
                                break;
                        }
                        break;
                }
            }

            if (reconocida)
            {
                e.Handled = true;
            }
        }
#endif

        private void Numero_Clicked(object sender, EventArgs e)
        {
            Button boton = (Button)sender;
            IngresarNumero(boton.Text);
        }

        private void IngresarNumero(string numero)
        {
            if (hayError)
            {
                LimpiarTodo();
            }

            if (resultadoMostrado)
            {
                lblOperacion.Text = "";
                operacion = "";
                resultadoMostrado = false;
            }

            if (nuevoNumero)
            {
                textoNumero = numero;
                nuevoNumero = false;
            }
            else
            {
                if (textoNumero == "0")
                {
                    textoNumero = numero;
                }
                else
                {
                    textoNumero += numero;
                }
            }

            MostrarNumero();
        }

        private void Decimal_Clicked(object sender, EventArgs e)
        {
            IngresarDecimal();
        }

        private void IngresarDecimal()
        {
            if (hayError)
            {
                LimpiarTodo();
            }

            if (resultadoMostrado)
            {
                lblOperacion.Text = "";
                operacion = "";
                resultadoMostrado = false;
            }

            if (nuevoNumero)
            {
                textoNumero = "0.";
                nuevoNumero = false;
            }
            else if (!textoNumero.Contains(".") &&
                     !textoNumero.Contains("E"))
            {
                textoNumero += ".";
            }

            MostrarNumero();
        }

        private void Operacion_Clicked(object sender, EventArgs e)
        {
            Button boton = (Button)sender;
            IngresarOperacion(boton.Text);
        }

        private void IngresarOperacion(string nuevaOperacion)
        {
            if (hayError)
            {
                return;
            }

            if (!LeerNumero(out double numeroActual))
            {
                MostrarError("Número inválido");
                return;
            }

            if (operacion != "" && !nuevoNumero)
            {
                if (!Calcular(numeroActual))
                {
                    return;
                }
            }
            else if (operacion == "")
            {
                primerNumero = numeroActual;
            }

            operacion = nuevaOperacion;

            lblOperacion.Text =
                Formatear(primerNumero) + " " + operacion;

            nuevoNumero = true;
            resultadoMostrado = false;
        }

        private void Igual_Clicked(object sender, EventArgs e)
        {
            CalcularIgual();
        }

        private void CalcularIgual()
        {
            if (operacion == "" ||
                nuevoNumero ||
                hayError)
            {
                return;
            }

            if (!LeerNumero(out double segundoNumero))
            {
                MostrarError("Número inválido");
                return;
            }

            double numeroAnterior = primerNumero;
            string operacionAnterior = operacion;

            if (!Calcular(segundoNumero))
            {
                return;
            }

            lblOperacion.Text =
                Formatear(numeroAnterior) + " " +
                operacionAnterior + " " +
                Formatear(segundoNumero) + " =";

            operacion = "";
            nuevoNumero = true;
            resultadoMostrado = true;
        }

        private double Sumar(double numero1, double numero2)
        {
            double resultado = numero1 + numero2;
            return resultado;
        }

        private double Restar(double numero1, double numero2)
        {
            double resultado = numero1 - numero2;
            return resultado;
        }

        private double Multiplicar(double numero1, double numero2)
        {
            double resultado = numero1 * numero2;
            return resultado;
        }

        private double Dividir(double numero1, double numero2)
        {
            double resultado = numero1 / numero2;
            return resultado;
        }

        private bool Calcular(double segundoNumero)
        {
            double resultado = 0;

            if (operacion == "+")
            {
                resultado = Sumar(primerNumero, segundoNumero);
            }
            else if (operacion == "−")
            {
                resultado = Restar(primerNumero, segundoNumero);
            }
            else if (operacion == "×")
            {
                resultado = Multiplicar(primerNumero, segundoNumero);
            }
            else if (operacion == "÷")
            {
                if (segundoNumero == 0)
                {
                    MostrarError("No se puede dividir entre cero");
                    return false;
                }

                resultado = Dividir(primerNumero, segundoNumero);
            }
            else
            {
                return false;
            }

            if (!double.IsFinite(resultado))
            {
                MostrarError("Resultado demasiado grande");
                return false;
            }

            primerNumero = resultado;

            textoNumero = resultado.ToString(
                "G15",
                CultureInfo.InvariantCulture);

            MostrarNumero();

            nuevoNumero = true;

            return true;
        }

        private void Limpiar_Clicked(object sender, EventArgs e)
        {
            LimpiarTodo();
        }

        private void LimpiarTodo()
        {
            primerNumero = 0;
            operacion = "";
            textoNumero = "0";

            nuevoNumero = true;
            resultadoMostrado = false;
            hayError = false;

            lblOperacion.Text = "";
            MostrarNumero();
        }

        private void Borrar_Clicked(object sender, EventArgs e)
        {
            BorrarUltimo();
        }

        private void BorrarUltimo()
        {
            if (hayError || resultadoMostrado)
            {
                LimpiarTodo();
                return;
            }

            if (nuevoNumero)
            {
                return;
            }

            if (textoNumero.Length <= 1 ||
                (textoNumero.Length == 2 &&
                 textoNumero.StartsWith("-")))
            {
                textoNumero = "0";
            }
            else
            {
                textoNumero =
                    textoNumero.Substring(
                        0,
                        textoNumero.Length - 1);
            }

            MostrarNumero();
        }

        private void Porcentaje_Clicked(object sender, EventArgs e)
        {
            if (hayError)
            {
                return;
            }

            if (!LeerNumero(out double numero))
            {
                MostrarError("Número inválido");
                return;
            }

            double resultado = numero / 100;

            if (!double.IsFinite(resultado))
            {
                MostrarError("Resultado demasiado grande");
                return;
            }

            textoNumero = resultado.ToString(
                "G15",
                CultureInfo.InvariantCulture);

            MostrarNumero();

            nuevoNumero = false;

            if (resultadoMostrado)
            {
                lblOperacion.Text = "";
                resultadoMostrado = false;
                operacion = "";
            }
        }

        private bool LeerNumero(out double numero)
        {
            return double.TryParse(
                textoNumero,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out numero);
        }

        private void MostrarNumero()
        {
            lblPantalla.Text = FormatearTexto(textoNumero);
        }

        private string Formatear(double numero)
        {
            string texto = numero.ToString(
                "G15",
                CultureInfo.InvariantCulture);

            return FormatearTexto(texto);
        }

        private string FormatearTexto(string texto)
        {
            if (texto.Contains("E") || texto.Contains("e"))
            {
                return texto.Replace('.', ',');
            }

            bool esNegativo = texto.StartsWith("-");

            if (esNegativo)
            {
                texto = texto.Substring(1);
            }

            string parteEntera = texto;
            string parteDecimal = "";

            int posicionPunto = texto.IndexOf('.');

            if (posicionPunto >= 0)
            {
                parteEntera = texto.Substring(0, posicionPunto);
                parteDecimal = texto.Substring(posicionPunto + 1);
            }

            StringBuilder numeroFormateado = new StringBuilder();

            for (int i = 0; i < parteEntera.Length; i++)
            {
                if (i > 0 &&
                    (parteEntera.Length - i) % 3 == 0)
                {
                    numeroFormateado.Append(".");
                }

                numeroFormateado.Append(parteEntera[i]);
            }

            string resultado = numeroFormateado.ToString();

            if (esNegativo)
            {
                resultado = "-" + resultado;
            }

            if (posicionPunto >= 0)
            {
                resultado += "," + parteDecimal;
            }

            return resultado;
        }

        private void MostrarError(string mensaje)
        {
            lblPantalla.Text = "Error";
            lblOperacion.Text = mensaje;

            primerNumero = 0;
            operacion = "";
            textoNumero = "0";

            nuevoNumero = true;
            resultadoMostrado = false;
            hayError = true;
        }
    }
}

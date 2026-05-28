using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;

namespace JuegoRpgIdkMan
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        Personaje jugador;
        Personaje enemigo1;
        Personaje enemigo2;
        Personaje enemigo3;
        Random rnd = new Random();

        //CONDICION PARA BLOQUEO
        bool jugadorBloqueando = false;

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        //FUNCION PARA CARGAR DATOS DE LOS ENEMIGOS
        public void CargarDatosEnemigo()
        {
            pbrVidaEnemigo1.Maximum = enemigo1.Vida;
            pbrVidaEnemigo1.Value = enemigo1.Vida;
            lblVidaEnemigo1.Text = enemigo1.Vida.ToString();
            lblEnemigo1.Text = enemigo1.Nombre.ToString();

            pbrVidaEnemigo2.Maximum = enemigo2.Vida;
            pbrVidaEnemigo2.Value = enemigo2.Vida;
            lblVidaEnemigo2.Text = enemigo2.Vida.ToString();
            lblEnemigo2.Text = enemigo2.Nombre.ToString();

            pbrVidaEnemigo3.Maximum = enemigo3.Vida;
            pbrVidaEnemigo3.Value = enemigo3.Vida;
            lblVidaEnemigo3.Text = enemigo3.Vida.ToString();
            lblEnemigo3.Text = enemigo3.Nombre.ToString();



        }

        //FUNCION PARA CARGAR LOS DATOS DE LOS JUGADORES
        public void CargarDatosJugador()
        {
            pbrVidaJugador.Maximum = jugador.Vida;
            pbrVidaJugador.Value = jugador.Vida;
            lblVidaJugador.Text = jugador.Vida.ToString();
            lblJugador.Text = jugador.Nombre.ToString();
        }

        //FUNCION PARA REFFRESCAR O RECARGAR LOS DATOS
        public void RefrescarDatos()
        {
            lblVidaJugador.Text = jugador.Vida.ToString();
            pbrVidaJugador.Value = jugador.Vida;

            lblVidaEnemigo1.Text = enemigo1.Vida.ToString();
            pbrVidaEnemigo1.Value = enemigo1.Vida;

            lblVidaEnemigo2.Text = enemigo2.Vida.ToString();
            pbrVidaEnemigo2.Value = enemigo2.Vida;

            lblVidaEnemigo3.Text = enemigo3.Vida.ToString();
            pbrVidaEnemigo3.Value = enemigo3.Vida;
        }

        //FUNCION PARA CUANDO LA VIDA DEL JUGADOR LLEGA A 0
        public void DerrotaYReinicio()
        {
            if (jugador.Vida == 0)
            {
                MessageBox.Show("Has muerto");
                MessageBox.Show("Reiniciando Partida");

                ronda = 1;
                VidaPocion = 5;
                btnAvanzarEtapa.Enabled = false;
                cmbPersonaje.Text = "";
                txtLog.Text = "";

                lblVidaEnemigo1.Text = "0";
                lblVidaEnemigo2.Text = "0";
                lblVidaEnemigo3.Text = "0";
                lblVidaJugador.Text = "0";
                lblNumPocionesHP.Text = "5";

                lblEnemigo1.Text = "";
                lblEnemigo2.Text = "";
                lblEnemigo3.Text = "";
                lblJugador.Text = "";

                pbEnemigo1.Image = null;
                pbEnemigo2.Image = null;
                pbEnemigo3.Image = null;
                pbJugador.Image = null;

                pbrVidaEnemigo1.Value = 0;
                pbrVidaEnemigo2.Value = 0;
                pbrVidaEnemigo3.Value = 0;
                pbrVidaJugador.Value = 0;

                cmbEnemigoObjetivo.Items.Clear();
                cmbEnemigoObjetivo.SelectedIndex = -1;
                cmbEnemigoObjetivo.Text = "";


            }
        }

        //LA MISMO FUNCION DE REINICIO PERO PARA CUANDO GANAS
        public void Reinicio()
        {

            MessageBox.Show("Reiniciando Partida");

            VidaPocion = 5;
            ronda = 1;
            cmbPersonaje.Text = "";
            txtLog.Text = "";

            lblVidaEnemigo1.Text = "0";
            lblVidaEnemigo2.Text = "0";
            lblVidaEnemigo3.Text = "0";
            lblVidaJugador.Text = "0";
            lblNumPocionesHP.Text = "5";

            lblEnemigo1.Text = "";
            lblEnemigo2.Text = "";
            lblEnemigo3.Text = "";
            lblJugador.Text = "";

            pbEnemigo1.Image = null;
            pbEnemigo2.Image = null;
            pbEnemigo3.Image = null;
            pbJugador.Image = null;

            pbrVidaEnemigo1.Value = 0;
            pbrVidaEnemigo2.Value = 0;
            pbrVidaEnemigo3.Value = 0;
            pbrVidaJugador.Value = 0;

            cmbEnemigoObjetivo.Items.Clear();
            cmbEnemigoObjetivo.SelectedIndex = -1;
            cmbEnemigoObjetivo.Text = "";



        }

        //FUNCION DE RONDAS DE ENEMIGOS
        int ronda = 1;
        public void RondaDeEnemigos()
        {
            //VERIFICA QUE SE AYA SELECCIONADO UN PERSONAJE
            if (pbJugador.Image != null)
            {
                switch (ronda)
                {
                    case 1:
                        MessageBox.Show("Ronda 1");
                        enemigo1 = new Slime();
                        pbEnemigo1.Image = Image.FromFile("Imagenes/slime.gif");
                        enemigo2 = new Slime();
                        pbEnemigo2.Image = Image.FromFile("Imagenes/slime.gif");
                        enemigo3 = new Slime();
                        pbEnemigo3.Image = Image.FromFile("Imagenes/slime.gif");

                        CargarDatosEnemigo();

                        ronda += 1;
                        break;
                    case 2:
                        MessageBox.Show("Ronda 2");
                        enemigo1 = new Lizard();
                        pbEnemigo1.Image = Image.FromFile("Imagenes/lizard.gif");
                        enemigo2 = new Slime();
                        pbEnemigo2.Image = Image.FromFile("Imagenes/slime.gif");
                        enemigo3 = new Lizard();
                        pbEnemigo3.Image = Image.FromFile("Imagenes/lizard.gif");

                        CargarDatosEnemigo();

                        ronda += 1;
                        break;
                    case 3:
                        MessageBox.Show("Ronda 3");
                        enemigo1 = new Slime();
                        pbEnemigo1.Image = Image.FromFile("Imagenes/slime.gif");
                        enemigo2 = new Ogro();
                        pbEnemigo2.Image = Image.FromFile("Imagenes/ogro.gif");
                        enemigo3 = new Lizard();
                        pbEnemigo3.Image = Image.FromFile("Imagenes/lizard.gif");

                        CargarDatosEnemigo();

                        ronda += 1;
                        break;
                    case 4:
                        MessageBox.Show("Ultima Ronda");
                        MessageBox.Show("EL PENITENTE");
                        enemigo1 = new Slime();
                        pbEnemigo1.Image = Image.FromFile("Imagenes/slime.gif");
                        enemigo2 = new PenitenteBoss();
                        pbEnemigo2.Image = Image.FromFile("Imagenes/penitente.gif");
                        enemigo3 = new Slime();
                        pbEnemigo3.Image = Image.FromFile("Imagenes/slime.gif");
                        CargarDatosEnemigo();

                        ronda += 1;
                        break;
                    case 5:
                        MessageBox.Show("Ganaste");
                        Reinicio();
                        break;
                }
            }
            else
            {
                MessageBox.Show("Selecciona un personaje");

            }
        }

        //FUNCION QUE EJECUTA PUES EL TUNRO ENEMIGO xd
        public void TurnoEnemigo()
        {

            List<Personaje> listaEnemigos = new List<Personaje> { enemigo1, enemigo2, enemigo3 };

            foreach (Personaje enemigoActual in listaEnemigos)
            {
                if (enemigoActual.Vida > 0)
                {

                    int dañoEnemigo = enemigoActual.Atacar();

                    if (jugadorBloqueando)
                    {
                        txtLog.AppendText($"Se realizo un bloqueo" + Environment.NewLine);
                        dañoEnemigo = (int)(dañoEnemigo * 0.2);
                    }

                    int probCritico = rnd.Next(0, 100);
                    if (probCritico <= enemigoActual.Critico)
                    {
                        dañoEnemigo = dañoEnemigo * 2;
                        jugador.Vida -= dañoEnemigo;
                        txtLog.AppendText($"{enemigoActual.Nombre} hizo un ataque critico!!" + Environment.NewLine);
                        txtLog.AppendText($"{jugador.Nombre} recibio {dañoEnemigo} de daño" + Environment.NewLine);


                        if (enemigoActual.Vida < 0)
                            enemigoActual.Vida = 0;

                        if (jugador.Vida < 0)
                            jugador.Vida = 0;
                    }
                    else
                    {
                        jugador.Vida -= dañoEnemigo;
                        txtLog.AppendText($"{enemigoActual.Nombre} hizo un ataque " + Environment.NewLine);
                        txtLog.AppendText($"{jugador.Nombre} recibio {dañoEnemigo} de daño" + Environment.NewLine);

                        if (enemigoActual.Vida < 0)
                            enemigoActual.Vida = 0;

                        if (jugador.Vida < 0)
                            jugador.Vida = 0;

                    }
                }
            }
            jugadorBloqueando = false;
            RefrescarDatos();
        }

        private void btnSeleccionarPJ_Click(object sender, EventArgs e)
        {
            //Seleccion de personaje
            if (cmbPersonaje.Text != "")
            {
                switch (cmbPersonaje.Text)
                {
                    case "Guerrero":
                        pbJugador.Image = Image.FromFile("Imagenes/guerrero.gif");
                        jugador = new Guerrero();
                        CargarDatosJugador();
                        break;
                    case "Mago":
                        pbJugador.Image = Image.FromFile("Imagenes/mago.gif");
                        jugador = new Mago();
                        CargarDatosJugador();
                        break;
                    case "Arquero":
                        pbJugador.Image = Image.FromFile("Imagenes/arquero.gif");
                        jugador = new Arquero();
                        CargarDatosJugador();
                        break;
                }
                btnAvanzarEtapa.Enabled = true;
            }
            else
            {
                MessageBox.Show("Selecciona un personaje");
            }

        }
        private void btnAtacar_Click(object sender, EventArgs e)
        {

            Personaje EnemigoObjetivo = null;
            int indice = cmbEnemigoObjetivo.SelectedIndex;

            if (indice == 0) EnemigoObjetivo = enemigo1;
            else if (indice == 1) EnemigoObjetivo = enemigo2;
            else if (indice == 2) EnemigoObjetivo = enemigo3;


            if (EnemigoObjetivo == null)
            {
                MessageBox.Show("Selecciona un personaje e inicia la partida");
            }
            else
            {
                if (EnemigoObjetivo.Vida != 0)
                {
                    if (pbJugador.Image != null && pbEnemigo1.Image != null && EnemigoObjetivo != null && cmbEnemigoObjetivo.Text != "")
                    {
                        if (jugador.Nombre == "Guerrero")
                        {
                            //JUGADOR ATACA
                            int dañoJugador = jugador.Atacar();
                            int probCritico = rnd.Next(0, 100);

                            if (probCritico <= jugador.Critico)
                            {
                                dañoJugador = dañoJugador * 2;
                                EnemigoObjetivo.Vida -= dañoJugador;
                                txtLog.AppendText(Environment.NewLine);
                                txtLog.AppendText($"{jugador.Nombre} realizo un corte critico!!" + Environment.NewLine);
                                txtLog.AppendText($"{EnemigoObjetivo.Nombre} recibe {dañoJugador} de daño " + Environment.NewLine);

                                if (EnemigoObjetivo.Vida < 0)
                                    EnemigoObjetivo.Vida = 0;
                            }
                            else
                            {
                                EnemigoObjetivo.Vida -= dañoJugador;
                                txtLog.AppendText(Environment.NewLine);
                                txtLog.AppendText($"{jugador.Nombre} realizo un corte" + Environment.NewLine);
                                txtLog.AppendText($"{EnemigoObjetivo.Nombre} recibe {dañoJugador} de daño " + Environment.NewLine);


                                if (EnemigoObjetivo.Vida < 0)
                                    EnemigoObjetivo.Vida = 0;

                            }


                        }
                    }
                    if (pbJugador.Image != null && pbEnemigo1.Image != null && EnemigoObjetivo != null && cmbEnemigoObjetivo.Text != "")
                    {
                        if (jugador.Nombre == "Arquero")
                        {
                            //JUGADOR ATACA
                            int dañoJugador = jugador.Atacar();
                            int probCritico = rnd.Next(0, 100);

                            if (probCritico <= jugador.Critico)
                            {
                                dañoJugador = dañoJugador * 2;
                                EnemigoObjetivo.Vida -= dañoJugador;
                                txtLog.AppendText(Environment.NewLine);
                                txtLog.AppendText($"{jugador.Nombre} realizo un disparo critico!!" + Environment.NewLine);
                                txtLog.AppendText($"{EnemigoObjetivo.Nombre} recibe {dañoJugador} de daño " + Environment.NewLine);

                                if (EnemigoObjetivo.Vida < 0)
                                    EnemigoObjetivo.Vida = 0;
                            }
                            else
                            {
                                EnemigoObjetivo.Vida -= dañoJugador;
                                txtLog.AppendText(Environment.NewLine);
                                txtLog.AppendText($"{jugador.Nombre} realizo un disparo" + Environment.NewLine);
                                txtLog.AppendText($"{EnemigoObjetivo.Nombre} recibe {dañoJugador} de daño " + Environment.NewLine);


                                if (EnemigoObjetivo.Vida < 0)
                                    EnemigoObjetivo.Vida = 0;

                            }

                        }
                        if (pbJugador.Image != null && pbEnemigo1.Image != null && EnemigoObjetivo != null && cmbEnemigoObjetivo.Text != "")
                        {
                            if (jugador.Nombre == "Mago")
                            {
                                //JUGADOR ATACA
                                int dañoJugador = jugador.Atacar();
                                int probCritico = rnd.Next(0, 100);

                                if (probCritico <= jugador.Critico)
                                {
                                    dañoJugador = dañoJugador * 2;
                                    EnemigoObjetivo.Vida -= dañoJugador;
                                    txtLog.AppendText(Environment.NewLine);
                                    txtLog.AppendText($"{jugador.Nombre} conjuro un proyectil critico!!" + Environment.NewLine);
                                    txtLog.AppendText($"{EnemigoObjetivo.Nombre} recibe {dañoJugador} de daño " + Environment.NewLine);

                                    if (EnemigoObjetivo.Vida < 0)
                                        EnemigoObjetivo.Vida = 0;
                                }
                                else
                                {
                                    EnemigoObjetivo.Vida -= dañoJugador;
                                    txtLog.AppendText(Environment.NewLine);
                                    txtLog.AppendText($"{jugador.Nombre} conjuro un proyectil" + Environment.NewLine);
                                    txtLog.AppendText($"{EnemigoObjetivo.Nombre} recibe {dañoJugador} de daño " + Environment.NewLine);


                                    if (EnemigoObjetivo.Vida < 0)
                                        EnemigoObjetivo.Vida = 0;

                                }

                            }
                        }

                        RefrescarDatos();

                        //INDICAR QUE EL ENEMIGO A MUERTO YAYA
                        if (EnemigoObjetivo.EstaVivo == false)
                        {
                            MessageBox.Show($"{EnemigoObjetivo.Nombre} a sido derrotado");
                        }
                        if (EnemigoObjetivo.EstaVivo == true && EnemigoObjetivo.Vida == 0)
                        {
                            EnemigoObjetivo.EstaVivo = false;

                            MessageBox.Show($"{EnemigoObjetivo.Nombre} a sido derrotado");

                            txtLog.AppendText(Environment.NewLine);
                            TurnoEnemigo();
                            RefrescarDatos();
                            DerrotaYReinicio();

                        }

                        if (EnemigoObjetivo.Vida != 0)
                        {
                            //ENEMIGO RESPONDE
                            txtLog.AppendText(Environment.NewLine);
                            TurnoEnemigo();

                            RefrescarDatos();

                            DerrotaYReinicio();
                        }
                    }
                    if (pbJugador.Image != null && pbEnemigo1.Image == null)
                    {
                        MessageBox.Show("Inicia la partida");
                    }
                    if (pbJugador.Image == null && pbEnemigo1.Image == null)
                    {
                        MessageBox.Show("Selecciona un personaje");
                    }
                }
            }
        }
        private void btnEspecial_Click(object sender, EventArgs e)
        {
            //ARAQUES ESPECIALES
            Personaje EnemigoObjetivo = null;
            int indice = cmbEnemigoObjetivo.SelectedIndex;

            if (indice == 0) EnemigoObjetivo = enemigo1;
            else if (indice == 1) EnemigoObjetivo = enemigo2;
            else if (indice == 2) EnemigoObjetivo = enemigo3;


            if (EnemigoObjetivo == null)
            {
                MessageBox.Show("Selecciona un personaje e inicia la partida");
            }
            else
            {
                if (EnemigoObjetivo.Vida != 0)
                {
                    if (pbJugador.Image != null && pbEnemigo1.Image != null && EnemigoObjetivo != null && cmbEnemigoObjetivo.Text != "")
                    {

                        if (jugador.Nombre == "Guerrero")
                        {
                            int dañoAtqEspecial = jugador.AtqEspecial();
                            EnemigoObjetivo.Vida -= dañoAtqEspecial;
                            jugador.Vida += dañoAtqEspecial;
                            txtLog.AppendText(Environment.NewLine);
                            txtLog.AppendText($"{jugador.Nombre} hace cortes roba vida" + Environment.NewLine);
                            txtLog.AppendText($"{EnemigoObjetivo.Nombre} recibe {dañoAtqEspecial} de daño " + Environment.NewLine);
                            txtLog.AppendText($"{jugador.Nombre} se cura {dañoAtqEspecial}" + Environment.NewLine);

                            if (EnemigoObjetivo.Vida < 0)
                                EnemigoObjetivo.Vida = 0;
                            if (jugador.Vida > pbrVidaJugador.Maximum)
                                jugador.Vida = pbrVidaJugador.Maximum;


                        }
                        if (jugador.Nombre == "Arquero")
                        {
                            int dañoAtqEspecial = jugador.AtqEspecial();
                            int probCritico = rnd.Next(0, 100);
                            if (probCritico <= 50)
                            {
                                EnemigoObjetivo.Vida -= dañoAtqEspecial;
                                txtLog.AppendText(Environment.NewLine);
                                txtLog.AppendText($"{jugador.Nombre} hace disparo certero" + Environment.NewLine);
                                txtLog.AppendText($"{EnemigoObjetivo.Nombre} recibe {dañoAtqEspecial} de daño " + Environment.NewLine);

                                if (EnemigoObjetivo.Vida < 0)
                                    EnemigoObjetivo.Vida = 0;


                            }
                            else
                            {
                                txtLog.AppendText(Environment.NewLine);
                                txtLog.AppendText($"{jugador.Nombre} hace disparo certero" + Environment.NewLine);
                                txtLog.AppendText($"El disparo fallo" + Environment.NewLine);

                            }

                        }
                        if (jugador.Nombre == "Mago")
                        {
                            enemigo1.Vida -= (int)(enemigo1.Vida / 2);
                            enemigo2.Vida -= (int)(enemigo2.Vida / 2);
                            enemigo3.Vida -= (int)(enemigo3.Vida / 2);

                            txtLog.AppendText(Environment.NewLine);
                            txtLog.AppendText($"{jugador.Nombre} hace explosion maldita" + Environment.NewLine);
                            txtLog.AppendText($"La vida de los enemigos a la mitad" + Environment.NewLine);
                            if (enemigo1.Vida < 0)
                                enemigo1.Vida = 0;
                            if (enemigo2.Vida < 0)
                                enemigo2.Vida = 0;
                            if (enemigo3.Vida < 0)
                                enemigo3.Vida = 0;





                        }

                        RefrescarDatos();

                        //INDICAR QUE EL ENEMIGO A MUERTO YAYA
                        if (EnemigoObjetivo.EstaVivo == false)
                        {
                            MessageBox.Show($"{EnemigoObjetivo.Nombre} a sido derrotado");
                        }
                        if (EnemigoObjetivo.EstaVivo == true && EnemigoObjetivo.Vida == 0)
                        {
                            EnemigoObjetivo.EstaVivo = false;

                            MessageBox.Show($"{EnemigoObjetivo.Nombre} a sido derrotado");

                            txtLog.AppendText(Environment.NewLine);
                            TurnoEnemigo();
                            RefrescarDatos();
                            DerrotaYReinicio();

                        }

                        if (EnemigoObjetivo.Vida != 0)
                        {
                            //ENEMIGO RESPONDE
                            txtLog.AppendText(Environment.NewLine);
                            TurnoEnemigo();

                            RefrescarDatos();

                            DerrotaYReinicio();
                        }
                    }
                    if (pbJugador.Image != null && pbEnemigo1.Image == null)
                    {
                        MessageBox.Show("Inicia la partida");
                    }
                    if (pbJugador.Image == null && pbEnemigo1.Image == null)
                    {
                        MessageBox.Show("Selecciona un personaje");
                    }
                }
            }
        }
        private void btnBloquear_Click(object sender, EventArgs e)
        {
            if (pbJugador.Image != null && pbEnemigo1.Image != null)
            {
                jugadorBloqueando = true;
                txtLog.AppendText(Environment.NewLine);
                TurnoEnemigo();
                RefrescarDatos();
            }
            if (pbJugador.Image != null && pbEnemigo1.Image == null)
            {
                MessageBox.Show("Inicia la partida");
            }
            if (pbJugador.Image == null && pbEnemigo1.Image == null)
            {
                MessageBox.Show("Selecciona un personaje");
            }
        }

        int VidaPocion = 5;
        private void btnCurar_Click(object sender, EventArgs e)
        {
            if (pbJugador.Image != null && pbEnemigo1.Image != null)
            {
                if (VidaPocion > 0)
                {
                    VidaPocion -= 1;
                    lblNumPocionesHP.Text = VidaPocion.ToString();
                    jugador.Vida += 100;
                    txtLog.AppendText(Environment.NewLine);
                    txtLog.AppendText($"{jugador.Nombre} usa una Pocion de vida" + Environment.NewLine);
                    txtLog.AppendText($"{jugador.Nombre} se curo 100 puntos de vida" + Environment.NewLine);

                    if (jugador.Vida > pbrVidaJugador.Maximum)
                        jugador.Vida = pbrVidaJugador.Maximum;

                    RefrescarDatos();
                }
                else
                {
                    MessageBox.Show("No te quedan pociones");
                }
            }
            if (pbJugador.Image != null && pbEnemigo1.Image == null)
            {
                MessageBox.Show("Inicia la partida");
            }
            if (pbJugador.Image == null && pbEnemigo1.Image == null)
            {
                MessageBox.Show("Selecciona un personaje");
            }
        }

        //GENERAR RONDAS DE ENEMIGOS Y AVANZAR DE RONDA
        private void btnAvanzarEtapa_Click(object sender, EventArgs e)
        {
            if (enemigo1 == null)
            {
                if (cmbEnemigoObjetivo.Items.Count == 0)
                {
                    btnAvanzarEtapa.Text = "Avanzar";
                    cmbEnemigoObjetivo.Items.Add("Enemigo1");
                    cmbEnemigoObjetivo.Items.Add("Enemigo2");
                    cmbEnemigoObjetivo.Items.Add("Enemigo3");
                    cmbEnemigoObjetivo.SelectedIndex = 0;
                }
                RondaDeEnemigos();
                return;
            }
            if (enemigo1.EstaVivo == false && enemigo2.EstaVivo == false && enemigo3.EstaVivo == false)
            {
                RondaDeEnemigos();
            }
            else
            {
                MessageBox.Show("Elimina a los enemigos para avanzar");
            }
        }

        private void cmbEnemigoObjetivo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

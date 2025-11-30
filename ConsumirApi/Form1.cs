using ConsumirApi.Models;
using ConsumirAPI.ControllerAPI;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ConsumirApi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private async Task<string> GetToken()
        {
            ControllerPokemon controller = new ControllerPokemon();
            return await controller.GetTokenAsync("admin", "admin");
        }

        private async void btnMostrar_Click_1(object sender, EventArgs e)
        {
            try
            {
                ControllerPokemon controller = new ControllerPokemon();
                string token = await controller.GetTokenAsync("admin", "admin");
                var listaPokemones = await controller.GetPokemonsAsync(token);

                dgDatos.DataSource = listaPokemones;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al consumir la API." + ex.Message);
            }
        }

        private async void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                string token = await GetToken();
                ControllerPokemon controller = new ControllerPokemon();

                PokemonModel newPokemon = new PokemonModel()
                {
                    // Id NO se envía si es 0 ? se autogenera en tu API
                    Name = txbNombre.Text,
                    Type = txbTipo.Text,
                    Level = int.Parse(txbNivel.Text),
                    Description = txbDescription.Text
                };

                bool result = await controller.CreatePokemonAsync(token, newPokemon);

                if (result)
                {
                    MessageBox.Show("Pokémon agregado correctamente");
                    btnMostrar_Click_1(null, null); // refrescar tabla
                }
                else
                {
                    MessageBox.Show("No se pudo agregar el Pokémon");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private async void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                string token = await GetToken();
                ControllerPokemon controller = new ControllerPokemon();

                int id = int.Parse(txbId.Text);

                PokemonModel updatedPokemon = new PokemonModel()
                {
                    Id = id,
                    Name = txbNombre.Text,
                    Type = txbTipo.Text,
                    Level = int.Parse(txbNivel.Text),
                    Description = txbDescription.Text
                };

                bool result = await controller.UpdatePokemonAsync(token, id, updatedPokemon);

                if (result)
                {
                    MessageBox.Show("Pokémon actualizado correctamente");
                    btnMostrar_Click_1(null, null); // refrescar tabla
                }
                else
                {
                    MessageBox.Show("No se pudo actualizar el Pokémon");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                string token = await GetToken();
                ControllerPokemon controller = new ControllerPokemon();

                int id = int.Parse(txbId.Text);

                bool result = await controller.DeletePokemonAsync(token, id);

                if (result)
                {
                    MessageBox.Show("Pokémon eliminado correctamente");
                    btnMostrar_Click_1(null, null); // refrescar tabla
                }
                else
                {
                    MessageBox.Show("No se pudo eliminar el Pokémon");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}

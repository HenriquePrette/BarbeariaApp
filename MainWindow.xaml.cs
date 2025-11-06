using BarbeariaApp.Data;    // Para termos acesso ao nosso BarbeariaContext
using BarbeariaApp.Models;  // Para termos acesso à nossa classe Agendamento
using System.Linq;          // Para usar o método .ToList()
using System.Windows;       // Para usar o MessageBox


namespace BarbeariaApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Agendamento _agendamentoSelecionado; // Variável para guardar o item selecionado

        private void CarregarAgendamentos()
        {
            using (var context = new BarbeariaContext())
            {
                // Busca todos os agendamentos no banco e os atribui à nossa DataGrid
                dgAgendamentos.ItemsSource = context.Agendamento.ToList();
            }
        }


        public MainWindow()
        {
            InitializeComponent();
            CarregarAgendamentos(); // Chamamos o método aqui!
        }

        private void btnSalvar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNomeCliente.Text) || string.IsNullOrWhiteSpace(txtServico.Text) || !dpData.SelectedDate.HasValue)
            {
                MessageBox.Show("Por favor, preencha todos os campos.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            using (var context = new BarbeariaContext())
            {
                if (_agendamentoSelecionado == null) // Criar
                {
                    var novoAgendamento = new Agendamento
                    {
                        NomeCliente = txtNomeCliente.Text,
                        Servico = txtServico.Text,
                        DataHora = dpData.SelectedDate.Value
                    };
                    context.Agendamento.Add(novoAgendamento);
                    MessageBox.Show("Agendamento salvo com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else // Atualizar
                {
                    var agendamentoParaAtualizar = context.Agendamento.Find(_agendamentoSelecionado.Id);
                    if (agendamentoParaAtualizar != null)
                    {
                        agendamentoParaAtualizar.NomeCliente = txtNomeCliente.Text;
                        agendamentoParaAtualizar.Servico = txtServico.Text;
                        agendamentoParaAtualizar.DataHora = dpData.SelectedDate.Value;
                    }
                    MessageBox.Show("Agendamento atualizado com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                context.SaveChanges();
            }
            CarregarAgendamentos();
            LimparFormulario();
        }

        private void LimparFormulario()
        {
            txtNomeCliente.Clear(); // ou txtNomeCliente.Text = "";
            txtServico.Clear();
            dpData.SelectedDate = null;
            _agendamentoSelecionado = null;
            dgAgendamentos.SelectedItem = null;
            btnExcluir.IsEnabled = false;
        }

        private void dgAgendamentos_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            // Pega o item selecionado na DataGrid e o converte para o tipo Agendamento
            _agendamentoSelecionado = dgAgendamentos.SelectedItem as Agendamento;
            if (_agendamentoSelecionado != null)
            {
                // Se um item foi selecionado, preenche o formulário com seus dados
                txtNomeCliente.Text = _agendamentoSelecionado.NomeCliente;
                txtServico.Text = _agendamentoSelecionado.Servico;
                dpData.SelectedDate = _agendamentoSelecionado.DataHora;

                // Habilita o botão de excluir
                btnExcluir.IsEnabled = true;
            }

        }

        private void btnLimpar_Click(object sender, RoutedEventArgs e)
        {
            LimparFormulario();

        }

        private void btnExcluir_Click(object sender, RoutedEventArgs e)
        {
            if (_agendamentoSelecionado == null)
            {
                MessageBox.Show("Selecione um agendamento para excluir.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var resultado = MessageBox.Show(
                $"Tem certeza que deseja excluir o agendamento de '{_agendamentoSelecionado.NomeCliente}'?",
                "Confirmação de Exclusão",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);
            if (resultado == MessageBoxResult.Yes)
            {
                using (var context = new BarbeariaContext())
                {
                    var agendamentoParaExcluir = context.Agendamento.Find(_agendamentoSelecionado.Id);
                    if (agendamentoParaExcluir != null)
                    {
                        context.Agendamento.Remove(agendamentoParaExcluir);
                        context.SaveChanges();
                    }
                }
                MessageBox.Show("Agendamento excluído com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
                CarregarAgendamentos();
                LimparFormulario();
            }

        }
    }
}
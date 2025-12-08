using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.VisualTree;
using System;
using System.Linq;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json;
using System.Net.Http.Json;
using System.Collections.Generic;
using System.Diagnostics;

namespace Xadrez.Views;

public partial class MainWindow : Window
{
    private HttpClient _httpClient;
    private Image? peça;
    private String? ultimo_clickado;
    private String? Nomedessaporra;
    private bool tem = false;

    public MainWindow()
    {
        _httpClient = new HttpClient();
        _httpClient.BaseAddress = new Uri("http://127.0.0.1:5000");
        InitializeComponent();
        //criar o tabuleiro pela as funções
        Creator_tabuleiro();
        //colocar a função dentro dele
        Reniciar.Click += RestartButton_Click;
    }
    //usado para reniciar o sistema quando o jogador quiser
    private void RestartButton_Click(object sender, RoutedEventArgs e)
    {
        // Garante que o lifetime é do tipo desktop para acessar Shutdown()
        if (Application.Current.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktopLifetime)
        {
            // 1. Obtém o caminho do executável atual
            string executablePath = Environment.ProcessPath;

            if (!string.IsNullOrEmpty(executablePath))
            {
                // 2. Inicia um novo processo do mesmo executável
                Process.Start(executablePath);

                // 3. Fecha o processo atual
                desktopLifetime.Shutdown();
            }
            else
            {
                // Tratar erro ou logar se o caminho do executável não puder ser encontrado
                Console.WriteLine("Não foi possível encontrar o caminho do executável para reiniciar.");
            }
        }
    }
    //ele vai ser usado para os rounds de que eles são e falar quem ganho
    public async Task<bool> Rounds(object? sender, String tipo, String acabo, bool mudar)
    {
        //tudo bem não vai explodir pelo menos não aqui
        String quem = texto_para_ver_quem_joga.Text.Substring(15);
        if (acabo == "não")
        {
            if (mudar == true)
            {
                if (quem == "Branco")
                {
                    texto_para_ver_quem_joga.Text = "Vez do jogador Bot";
                    var minimap = new List<List<int>>();
                    //pegando os dados de todas as casas pelo For 2 times
                    for (int i = 0; i < 8; i++)
                    {
                        var linha = new List<int>();
                        for (int j = 0; j < 8; j++)
                        {
                            foreach (var canva in colocal_colocar.Children.OfType<Canvas>())
                            {
                                if (canva.Name == $"x{j}y{i}")
                                {
                                    if (canva.Children.Count > 0)
                                    {
                                        foreach (var child in canva.Children.OfType<Image>())
                                        {
                                            //tudo bem não vai explodir pelo menos não aqui
                                            String nome_da_peça = child.Name.Split(",")[0];
                                            if (child.Name.Split(",")[1] == "branco")
                                            {
                                                var nome_das_peças = new List<String> { "peão", "cavalo", "bispo", "torre", "rainha", "rei" };
                                                int possibilidade = -1;
                                                foreach (string test in nome_das_peças)
                                                {
                                                    if (test.ToLower() == nome_da_peça.ToLower())
                                                    {
                                                        linha.Add(possibilidade);
                                                    }
                                                    else { --possibilidade; }
                                                }
                                            }
                                            else
                                            {
                                                var nome_das_peças = new List<String> { "peão", "cavalo", "bispo", "torre", "rainha", "rei" };
                                                int possibilidade = 1;
                                                foreach (string test in nome_das_peças)
                                                {
                                                    if (test.ToLower() == nome_da_peça.ToLower())
                                                    {
                                                        linha.Add(possibilidade);
                                                    }
                                                    else { ++possibilidade; }
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        linha.Add(0);
                                    }
                                }
                            }
                        }
                        minimap.Add(linha);
                    }
                    try
                    {
                        List<string> stringsInternas = minimap.Select(innerList => string.Join(",", innerList)).ToList();
                        // O método PostAsJsonAsync define automaticamente o Content-Type como application/json
                        HttpResponseMessage response = await _httpClient.PostAsJsonAsync("/IA_Final", minimap);
                        // Garante que a resposta foi bem-sucedida (status code 2xx)
                        response.EnsureSuccessStatusCode();
                        // Opcional: lê e exibe a resposta do servidor FastAPI
                        string respostaServidor = await response.Content.ReadAsStringAsync();
                        using (JsonDocument document = JsonDocument.Parse(respostaServidor))
                        {
                            JsonElement root = document.RootElement;
                            string status = root.GetProperty("Decisao").GetString();
                            string posição_atual = status.Split("to")[0].Trim();
                            string posição_para_colocar = status.Split("to")[1].Trim();
                            Console.WriteLine("deu certo");
                            foreach (var imagens in colocal_colocar.GetVisualDescendants().OfType<Image>())
                            {
                                if (imagens.Tag as String == posição_atual.Split(",")[1])
                                {
                                    Console.WriteLine("deu certo1");
                                    foreach (var canvas1 in colocal_colocar.Children.OfType<Canvas>())
                                    {
                                        Console.WriteLine("deu certo2");
                                        if (canvas1.Name == posição_atual.Split(",")[1])
                                        {
                                            Console.WriteLine("deu certo3");
                                            canvas1.Children.Remove(imagens);   
                                            foreach (var canvas in colocal_colocar.Children.OfType<Canvas>())
                                            {
                                                if (canvas.Name == posição_para_colocar)
                                                {
                                                    Console.WriteLine("deu certo4");
                                                    imagens.Tag = canvas.Name;
                                                    canvas.Children.Clear();
                                                    canvas.Children.Add(imagens);
                                                    break;
                                                }
                                            }
                                            break;
                                        }
                                    }
                                    break;
                                }
                            }
                        }
                        texto_para_ver_quem_joga.Text = "Vez do jogador Branco";
                    }
                    catch (HttpRequestException e)
                    {
                        Console.WriteLine($"\nExceção na requisição: {e.Message}");
                        texto_para_ver_quem_joga.Text = "Vez do jogador Branco";
                    }
                }
                else
                {
                    texto_para_ver_quem_joga.Text = "Vez do jogador Branco";
                }
            }
            if (quem.ToLower() == tipo)
            {
                return true;
            }
            else { return false; }
        }
        else
        {
            texto_para_ver_quem_joga.Text = $"{quem} ganho o jogo";
            colocal_colocar.IsHitTestVisible = false;
            return false;
        }
    }

    //usado para matar as peças de forma facil
    public void matar_as_peças(object? sender, String localidade)
    {
        foreach (var imagens in colocal_colocar.GetVisualDescendants().OfType<Image>())
        {
            //tudo bem não vai explodir pelo menos não aqui
            if (imagens.Tag == localidade)
            {
                foreach (var Canvas in colocal_colocar.Children.OfType<Canvas>())
                {
                    if (Canvas.Name == localidade)
                    {
                        if (imagens.Name.Split(",")[0] == "rei")
                        {
                            tem = true;
                        }
                        Canvas.Children.Remove(imagens);
                        break;
                    }
                }
                break;
            }
        }
    }

    // mover peças do xadrez e da a localidade para os jogadores
    public async void mover_peças(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            if (sender is Image test)
            {
                //tudo bem não vai explodir pelo menos não aqui
                String? name = test.Name.Split(",")[0];
                String? peão = test.Name;
                string? tag = test.Tag as string;
                bool éparasair = false;
                foreach (var Canvas in colocal_colocar.Children.OfType<Canvas>())
                {
                    if (Canvas.Name == tag)
                    {
                        foreach (var imagens in colocal_colocar.GetVisualDescendants().OfType<Image>())
                        {//tudo bem não vai explodir pelo menos não aqui
                            if (imagens.Tag == tag)
                            {
                                if (Nomedessaporra != null && Nomedessaporra.Split(",")[1] == imagens.Name.Split(",")[1])
                                {
                                    break;
                                }
                                else
                                {
                                    if (Canvas.Background == Brushes.Aqua)
                                    {
                                        éparasair = true;
                                        break;
                                    }
                                }
                            }
                        }
                    }
                }
                if (éparasair)
                {
                    //tudo bem não vai explodir pelo menos não aqui
                    matar_as_peças(sender, tag);
                    return;
                }
                bool pode_mover_ou_não = await Rounds(sender, test.Name.Split(",")[1], "não", false);
                if (pode_mover_ou_não == false)
                {
                    return;
                }
                this.ultimo_clickado = tag;
                this.Nomedessaporra = test.Name;
                //tudo bem não vai explodir pelo menos não aqui
                int y = int.Parse(tag.Substring(3, 1));
                int x = int.Parse(tag.Substring(1, 1));
                foreach (var Canvas in colocal_colocar.Children.OfType<Canvas>())
                {
                    if (Canvas.Background == Brushes.Aqua)
                    {
                        //tudo bem não vai explodir pelo menos não aqui
                        int y_canva = int.Parse(Canvas.Name.Substring(3, 1));
                        int x_canva = int.Parse(Canvas.Name.Substring(1, 1));
                        int ata = (x_canva + y_canva) % 2;
                        if (ata == 0)
                        {
                            Canvas.Background = Brushes.Black;
                        }
                        else
                        {
                            Canvas.Background = Brushes.White;
                        }
                    }
                }
                if (peão == "peão,preto")
                {
                    foreach (var Canvas in colocal_colocar.Children.OfType<Canvas>())
                    {
                        if (Canvas.Name == $"x{x + 1}y{y + 1}")
                        {
                            if (Canvas.Children.Count > 0)
                            {
                                Canvas.Background = Brushes.Aqua;
                            }
                        }
                        if (Canvas.Name == $"x{x - 1}y{y + 1}")
                        {
                            if (Canvas.Children.Count > 0)
                            {
                                Canvas.Background = Brushes.Aqua;
                            }
                        }
                    }
                    if (y == 1)
                    {
                        for (int i = 1; i < 3; i++)
                        {
                            bool pode = true;
                            int newY = y + i;
                            foreach (var Canvas in colocal_colocar.Children.OfType<Canvas>())
                            {
                                if (Canvas.Name == $"x{x}y{newY}")
                                {
                                    if (Canvas.Children.Count > 0)
                                    {
                                        pode = false;
                                        break;
                                    }
                                    else
                                    {
                                        Canvas.Background = Brushes.Aqua;
                                        break;
                                    }
                                }
                            }
                            if (pode == false)
                            {
                                break;
                            }
                            else
                            {
                                continue;
                            }
                        }
                    }
                    else
                    {
                        foreach (var Canvas in colocal_colocar.Children.OfType<Canvas>())
                        {
                            if (Canvas.Name == $"x{x}y{y + 1}")
                            {
                                if (Canvas.Children.Count > 0)
                                {
                                    break;
                                }
                                else
                                {
                                    Canvas.Background = Brushes.Aqua;
                                    break;
                                }
                            }
                        }
                    }
                }
                if (peão == "peão,branco")
                {
                    foreach (var Canvas in colocal_colocar.Children.OfType<Canvas>())
                    {
                        if (Canvas.Name == $"x{x + 1}y{y - 1}")
                        {
                            if (Canvas.Children.Count > 0)
                            {
                                Canvas.Background = Brushes.Aqua;
                            }
                        }
                        if (Canvas.Name == $"x{x - 1}y{y - 1}")
                        {
                            if (Canvas.Children.Count > 0)
                            {
                                Canvas.Background = Brushes.Aqua;
                            }
                        }
                    }
                    if (y == 6)
                    {
                        for (int i = 1; i < 3; i++)
                        {
                            bool pode = true;
                            int newY = y - i;
                            foreach (var Canvas in colocal_colocar.Children.OfType<Canvas>())
                            {
                                if (Canvas.Name == $"x{x}y{newY}")
                                {
                                    if (Canvas.Children.Count > 0)
                                    {
                                        pode = false;
                                        break;
                                    }
                                    else
                                    {
                                        Canvas.Background = Brushes.Aqua;
                                        break;
                                    }
                                }
                            }
                            if (pode == false)
                            {
                                break;
                            }
                            else
                            {
                                continue;
                            }
                        }
                    }
                    else
                    {
                        foreach (var Canvas in colocal_colocar.Children.OfType<Canvas>())
                        {
                            if (Canvas.Name == $"x{x}y{y - 1}")
                            {
                                if (Canvas.Children.Count > 0)
                                {
                                    break;
                                }
                                else
                                {
                                    Canvas.Background = Brushes.Aqua;
                                    break;
                                }
                            }
                        }
                    }
                }
                if (name == "rainha")
                {
                    for (int i = 1; i < 9; i++)
                    {
                        bool pode = true;
                        int newX = x + i;
                        int newY = y + i;
                        foreach (var Canvas in colocal_colocar.Children.OfType<Canvas>())
                        {
                            if (Canvas.Name == $"x{newX}y{newY}")
                            {
                                if (Canvas.Children.Count > 0)
                                {
                                    Canvas.Background = Brushes.Aqua;
                                    pode = false;
                                    break;
                                }
                                else
                                {
                                    Canvas.Background = Brushes.Aqua;
                                    break;
                                }
                            }
                        }
                        if (pode)
                        {
                            continue;
                        }
                        else
                        {
                            break;
                        }
                    }
                    for (int i = 1; i < 9; i++)
                    {
                        bool pode = true;
                        int newX = x - i;
                        int newY = y + i;
                        foreach (var Canvas in colocal_colocar.Children.OfType<Canvas>())
                        {
                            if (Canvas.Name == $"x{newX}y{newY}")
                            {
                                if (Canvas.Children.Count > 0)
                                {
                                    Canvas.Background = Brushes.Aqua;
                                    pode = false;
                                    break;
                                }
                                else
                                {
                                    Canvas.Background = Brushes.Aqua;
                                    break;
                                }
                            }
                        }
                        if (pode)
                        {
                            continue;
                        }
                        else
                        {
                            break;
                        }
                    }
                    for (int i = 1; i < 9; i++)
                    {
                        bool pode = true;
                        int newX = x + i;
                        int newY = y - i;
                        foreach (var Canvas in colocal_colocar.Children.OfType<Canvas>())
                        {
                            if (Canvas.Name == $"x{newX}y{newY}")
                            {
                                if (Canvas.Children.Count > 0)
                                {
                                    Canvas.Background = Brushes.Aqua;
                                    pode = false;
                                    break;
                                }
                                else
                                {
                                    Canvas.Background = Brushes.Aqua;
                                    break;
                                }
                            }
                        }
                        if (pode)
                        {
                            continue;
                        }
                        else
                        {
                            break;
                        }
                    }
                    for (int i = 1; i < 9; i++)
                    {
                        bool pode = true;
                        int newX = x - i;
                        int newY = y - i;
                        foreach (var Canvas in colocal_colocar.Children.OfType<Canvas>())
                        {
                            if (Canvas.Name == $"x{newX}y{newY}")
                            {
                                if (Canvas.Children.Count > 0)
                                {
                                    Canvas.Background = Brushes.Aqua;
                                    pode = false;
                                    break;
                                }
                                else
                                {
                                    Canvas.Background = Brushes.Aqua;
                                    break;
                                }
                            }
                        }
                        if (pode)
                        {
                            continue;
                        }
                        else
                        {
                            break;
                        }
                    }
                    for (int i = 1; i < 9; i++)
                    {
                        bool pode = true;
                        int newY = y - i;
                        foreach (var Canvas in colocal_colocar.Children.OfType<Canvas>())
                        {
                            if (Canvas.Name == $"x{x}y{newY}")
                            {
                                if (Canvas.Children.Count > 0)
                                {
                                    Canvas.Background = Brushes.Aqua;
                                    pode = false;
                                    break;
                                }
                                else
                                {
                                    Canvas.Background = Brushes.Aqua;
                                    break;
                                }
                            }
                        }
                        if (pode)
                        {
                            continue;
                        }
                        else
                        {
                            break;
                        }
                    }
                    for (int i = 1; i < 9; i++)
                    {
                        bool pode = true;
                        int newY = y + i;
                        foreach (var Canvas in colocal_colocar.Children.OfType<Canvas>())
                        {
                            if (Canvas.Name == $"x{x}y{newY}")
                            {
                                if (Canvas.Children.Count > 0)
                                {
                                    Canvas.Background = Brushes.Aqua;
                                    pode = false;
                                    break;
                                }
                                else
                                {
                                    Canvas.Background = Brushes.Aqua;
                                    break;
                                }
                            }
                        }
                        if (pode)
                        {
                            continue;
                        }
                        else
                        {
                            break;
                        }
                    }
                    for (int i = 1; i < 9; i++)
                    {
                        bool pode = true;
                        int newX = x + i;
                        foreach (var Canvas in colocal_colocar.Children.OfType<Canvas>())
                        {
                            if (Canvas.Name == $"x{newX}y{y}")
                            {
                                if (Canvas.Children.Count > 0)
                                {
                                    Canvas.Background = Brushes.Aqua;
                                    pode = false;
                                    break;
                                }
                                else
                                {
                                    Canvas.Background = Brushes.Aqua;
                                    break;
                                }
                            }
                        }
                        if (pode)
                        {
                            continue;
                        }
                        else
                        {
                            break;
                        }
                    }
                    for (int i = 1; i < 9; i++)
                    {
                        bool pode = true;
                        int newX = x - i;
                        foreach (var Canvas in colocal_colocar.Children.OfType<Canvas>())
                        {
                            if (Canvas.Name == $"x{newX}y{y}")
                            {
                                if (Canvas.Children.Count > 0)
                                {
                                    Canvas.Background = Brushes.Aqua;
                                    pode = false;
                                    break;
                                }
                                else
                                {
                                    Canvas.Background = Brushes.Aqua;
                                    break;
                                }
                            }
                        }
                        if (pode)
                        {
                            continue;
                        }
                        else
                        {
                            break;
                        }
                    }
                }
                if (name == "rei")
                {
                    foreach (var Canvas in colocal_colocar.Children.OfType<Canvas>())
                    {
                        if (Canvas.Name == $"x{x}y{y + 1}")
                        {
                            Canvas.Background = Brushes.Aqua;
                        }
                        if (Canvas.Name == $"x{x + 1}y{y + 1}")
                        {
                            Canvas.Background = Brushes.Aqua;
                        }
                        if (Canvas.Name == $"x{x + 1}y{y - 1}")
                        {
                            Canvas.Background = Brushes.Aqua;
                        }
                        if (Canvas.Name == $"x{x - 1}y{y - 1}")
                        {
                            Canvas.Background = Brushes.Aqua;
                        }
                        if (Canvas.Name == $"x{x}y{y - 1}")
                        {
                            Canvas.Background = Brushes.Aqua;
                        }
                        if (Canvas.Name == $"x{x + 1}y{y}")
                        {
                            Canvas.Background = Brushes.Aqua;
                        }
                        if (Canvas.Name == $"x{x - 1}y{y}")
                        {
                            Canvas.Background = Brushes.Aqua;
                        }
                        if (Canvas.Name == $"x{x - 1}y{y + 1}")
                        {
                            Canvas.Background = Brushes.Aqua;
                        }
                    }
                }
                if (name == "torre")
                {
                    for (int i = 1; i < 9; i++)
                    {
                        bool pode = true;
                        int newY = y - i;
                        foreach (var Canvas in colocal_colocar.Children.OfType<Canvas>())
                        {
                            if (Canvas.Name == $"x{x}y{newY}")
                            {
                                if (Canvas.Children.Count > 0)
                                {
                                    Canvas.Background = Brushes.Aqua;
                                    pode = false;
                                    break;
                                }
                                else
                                {
                                    Canvas.Background = Brushes.Aqua;
                                    break;
                                }
                            }
                        }
                        if (pode)
                        {
                            continue;
                        }
                        else
                        {
                            break;
                        }
                    }
                    for (int i = 1; i < 9; i++)
                    {
                        bool pode = true;
                        int newY = y + i;
                        foreach (var Canvas in colocal_colocar.Children.OfType<Canvas>())
                        {
                            if (Canvas.Name == $"x{x}y{newY}")
                            {
                                if (Canvas.Children.Count > 0)
                                {
                                    Canvas.Background = Brushes.Aqua;
                                    pode = false;
                                    break;
                                }
                                else
                                {
                                    Canvas.Background = Brushes.Aqua;
                                    break;
                                }
                            }
                        }
                        if (pode)
                        {
                            continue;
                        }
                        else
                        {
                            break;
                        }
                    }
                    for (int i = 1; i < 9; i++)
                    {
                        bool pode = true;
                        int newX = x + i;
                        foreach (var Canvas in colocal_colocar.Children.OfType<Canvas>())
                        {
                            if (Canvas.Name == $"x{newX}y{y}")
                            {
                                if (Canvas.Children.Count > 0)
                                {
                                    Canvas.Background = Brushes.Aqua;
                                    pode = false;
                                    break;
                                }
                                else
                                {
                                    Canvas.Background = Brushes.Aqua;
                                    break;
                                }
                            }
                        }
                        if (pode)
                        {
                            continue;
                        }
                        else
                        {
                            break;
                        }
                    }
                    for (int i = 1; i < 9; i++)
                    {
                        bool pode = true;
                        int newX = x - i;
                        foreach (var Canvas in colocal_colocar.Children.OfType<Canvas>())
                        {
                            if (Canvas.Name == $"x{newX}y{y}")
                            {
                                if (Canvas.Children.Count > 0)
                                {
                                    Canvas.Background = Brushes.Aqua;
                                    pode = false;
                                    break;
                                }
                                else
                                {
                                    Canvas.Background = Brushes.Aqua;
                                    break;
                                }
                            }
                        }
                        if (pode)
                        {
                            continue;
                        }
                        else
                        {
                            break;
                        }
                    }
                }
                if (name == "bispo")
                {
                    for (int i = 1; i < 9; i++)
                    {
                        bool pode = true;
                        int newX = x + i;
                        int newY = y + i;
                        foreach (var Canvas in colocal_colocar.Children.OfType<Canvas>())
                        {
                            if (Canvas.Name == $"x{newX}y{newY}")
                            {
                                if (Canvas.Children.Count > 0)
                                {
                                    Canvas.Background = Brushes.Aqua;
                                    pode = false;
                                    break;
                                }
                                else
                                {
                                    Canvas.Background = Brushes.Aqua;
                                    break;
                                }
                            }
                        }
                        if (pode)
                        {
                            continue;
                        }
                        else
                        {
                            break;
                        }
                    }
                    for (int i = 1; i < 9; i++)
                    {
                        bool pode = true;
                        int newX = x - i;
                        int newY = y + i;
                        foreach (var Canvas in colocal_colocar.Children.OfType<Canvas>())
                        {
                            if (Canvas.Name == $"x{newX}y{newY}")
                            {
                                if (Canvas.Children.Count > 0)
                                {
                                    Canvas.Background = Brushes.Aqua;
                                    pode = false;
                                    break;
                                }
                                else
                                {
                                    Canvas.Background = Brushes.Aqua;
                                    break;
                                }
                            }
                        }
                        if (pode)
                        {
                            continue;
                        }
                        else
                        {
                            break;
                        }
                    }
                    for (int i = 1; i < 9; i++)
                    {
                        bool pode = true;
                        int newX = x + i;
                        int newY = y - i;
                        foreach (var Canvas in colocal_colocar.Children.OfType<Canvas>())
                        {
                            if (Canvas.Name == $"x{newX}y{newY}")
                            {
                                if (Canvas.Children.Count > 0)
                                {
                                    Canvas.Background = Brushes.Aqua;
                                    pode = false;
                                    break;
                                }
                                else
                                {
                                    Canvas.Background = Brushes.Aqua;
                                    break;
                                }
                            }
                        }
                        if (pode)
                        {
                            continue;
                        }
                        else
                        {
                            break;
                        }
                    }
                    for (int i = 1; i < 9; i++)
                    {
                        bool pode = true;
                        int newX = x - i;
                        int newY = y - i;
                        foreach (var Canvas in colocal_colocar.Children.OfType<Canvas>())
                        {
                            if (Canvas.Name == $"x{newX}y{newY}")
                            {
                                if (Canvas.Children.Count > 0)
                                {
                                    Canvas.Background = Brushes.Aqua;
                                    pode = false;
                                    break;
                                }
                                else
                                {
                                    Canvas.Background = Brushes.Aqua;
                                    break;
                                }
                            }
                        }
                        if (pode)
                        {
                            continue;
                        }
                        else
                        {
                            break;
                        }
                    }
                }
                if (name == "cavalo")
                {
                    foreach (var Canvas in colocal_colocar.Children.OfType<Canvas>())
                    {
                        int newX1 = x + 2;
                        int newX2 = x - 2;
                        int newY3 = y + 2;
                        int newY4 = y - 2;
                        int newX31 = x + 1;
                        int newX32 = x - 1;
                        int newY12 = y + 1;
                        int newY11 = y - 1;
                        if (Canvas.Name == $"x{newX1}y{newY11}")
                        {
                            Canvas.Background = Brushes.Aqua;
                        }
                        if (Canvas.Name == $"x{newX1}y{newY12}")
                        {
                            Canvas.Background = Brushes.Aqua;
                        }
                        if (Canvas.Name == $"x{newX2}y{newY11}")
                        {
                            Canvas.Background = Brushes.Aqua;
                        }
                        if (Canvas.Name == $"x{newX2}y{newY12}")
                        {
                            Canvas.Background = Brushes.Aqua;
                        }
                        if (Canvas.Name == $"x{newX31}y{newY3}")
                        {
                            Canvas.Background = Brushes.Aqua;
                        }
                        if (Canvas.Name == $"x{newX32}y{newY3}")
                        {
                            Canvas.Background = Brushes.Aqua;
                        }
                        if (Canvas.Name == $"x{newX31}y{newY4}")
                        {
                            Canvas.Background = Brushes.Aqua;
                        }
                        if (Canvas.Name == $"x{newX32}y{newY4}")
                        {
                            Canvas.Background = Brushes.Aqua;
                        }
                    }
                }
            }
            else if (sender is Canvas oi)
            {
                foreach (var imagens in colocal_colocar.GetVisualDescendants().OfType<Image>())
                {
                    if (imagens.Tag == ultimo_clickado)
                    {
                        if (oi.Background == Brushes.Aqua)
                        {
                            foreach (var Canvas in colocal_colocar.Children.OfType<Canvas>())
                            {
                                if (Canvas.Name == ultimo_clickado)
                                {
                                    Canvas.Children.Remove(imagens);
                                    break;
                                }
                            }
                            foreach (var Canvas in colocal_colocar.Children.OfType<Canvas>())
                            {
                                if (Canvas.Name == oi.Name)
                                {
                                    imagens.Tag = $"{oi.Name}";
                                    Canvas.Children.Add(imagens);
                                    if (tem)
                                    {
                                        await Rounds(sender, imagens.Name.Split(",")[1], "sim", false);
                                    }
                                    else
                                    {
                                        await Rounds(sender, imagens.Name.Split(",")[1], "não", true);
                                    }
                                }
                                if (Canvas.Background == Brushes.Aqua)
                                {
                                    //tudo bem não vai explodir pelo menos não aqui
                                    int y_canva = int.Parse(Canvas.Name.Substring(3, 1));
                                    int x_canva = int.Parse(Canvas.Name.Substring(1, 1));
                                    int ata = (x_canva + y_canva) % 2;
                                    if (ata == 0)
                                    {
                                        Canvas.Background = Brushes.Black;
                                    }
                                    else
                                    {
                                        Canvas.Background = Brushes.White;
                                    }
                                }
                            }
                            break;
                        }
                        else
                        {
                            continue;
                        }
                    }
                }
            }
        }
    }
    //Mover o app pelo dock.painel=Top
    public void Mover_o_App(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            BeginMoveDrag(e);
        }
    }

    //fechar o aplicativo
    public void sair(object? sender, RoutedEventArgs e)
    {
        this.Close();
    }

    //minimizar o app
    public void minimizar(object? sender, RoutedEventArgs e)
    {
        this.WindowState = WindowState.Minimized;
    }

    //maximizar o app
    public void maximizar(object sender, RoutedEventArgs e)
    {
        if (this.WindowState == WindowState.Maximized)
        {
            this.WindowState = WindowState.Normal;
        }
        else
        {
            this.WindowState = WindowState.Maximized;
        }
    }


    //criar o tabuleiro do xadrez e as peças
    public void Creator_tabuleiro()
    {
        for (int y = 0; y < 8; y++)
        {
            for (int x = 0; x < 8; x++)
            {
                int test = (x + y) % 2;
                Canvas quadradoContainer;
                if (test == 0)
                {
                    quadradoContainer = new Canvas { Width = 78, Height = 78, Name = $"x{x}y{y}", Background = Brushes.Black };
                }
                else
                {
                    quadradoContainer = new Canvas { Width = 78, Height = 78, Name = $"x{x}y{y}", Background = Brushes.White };
                }
                quadradoContainer.PointerPressed += mover_peças;
                if (y == 0)
                {
                    // peças bispo, cavalo, torre, rainha e rei do preto
                    if (x == 0 || x == 7)
                    {
                        peça = new Image { Width = 78, Height = 78, Name = "torre,preto", Source = new Bitmap("C:/Users/User/Desktop/Projetos/C#/Avalonia/Xadrez/Assets/peças/br.png"), Tag = $"x{x}y{y}" };
                        peça.PointerPressed += mover_peças;
                        quadradoContainer.Children.Add(peça);
                    }
                    if (x == 1 || x == 6)
                    {
                        peça = new Image { Width = 78, Height = 78, Name = "cavalo,preto", Source = new Bitmap("C:/Users/User/Desktop/Projetos/C#/Avalonia/Xadrez/Assets/peças/bn.png"), Tag = $"x{x}y{y}" };
                        peça.PointerPressed += mover_peças;
                        quadradoContainer.Children.Add(peça);
                    }
                    if (x == 2 || x == 5)
                    {
                        peça = new Image { Width = 78, Height = 78, Name = "bispo,preto", Source = new Bitmap("C:/Users/User/Desktop/Projetos/C#/Avalonia/Xadrez/Assets/peças/bb.png"), Tag = $"x{x}y{y}" };
                        peça.PointerPressed += mover_peças;
                        quadradoContainer.Children.Add(peça);
                    }
                    if (x == 4)
                    {
                        peça = new Image { Width = 78, Height = 78, Name = "rainha,preto", Source = new Bitmap("C:/Users/User/Desktop/Projetos/C#/Avalonia/Xadrez/Assets/peças/bq.png"), Tag = $"x{x}y{y}" };
                        peça.PointerPressed += mover_peças;
                        quadradoContainer.Children.Add(peça);
                    }
                    if (x == 3)
                    {
                        peça = new Image { Width = 78, Height = 78, Name = "rei,preto", Source = new Bitmap("C:/Users/User/Desktop/Projetos/C#/Avalonia/Xadrez/Assets/peças/bk.png"), Tag = $"x{x}y{y}" };
                        peça.PointerPressed += mover_peças;
                        quadradoContainer.Children.Add(peça);
                    }
                }
                //peão do preto
                if (y == 1)
                {
                    peça = new Image { Width = 78, Height = 78, Name = "peão,preto", Source = new Bitmap("C:/Users/User/Desktop/Projetos/C#/Avalonia/Xadrez/Assets/peças/bp.png"), Tag = $"x{x}y{y}" };
                    peça.PointerPressed += mover_peças;
                    quadradoContainer.Children.Add(peça);
                }
                //peão do branco
                if (y == 6)
                {
                    peça = new Image { Width = 78, Height = 78, Name = "peão,branco", Source = new Bitmap("C:/Users/User/Desktop/Projetos/C#/Avalonia/Xadrez/Assets/peças/wp.png"), Tag = $"x{x}y{y}" };
                    peça.PointerPressed += mover_peças;
                    quadradoContainer.Children.Add(peça);
                }
                if (y == 7)
                {
                    // peças bispo, cavalo, torre, rainha e rei do branco
                    if (x == 0 || x == 7)
                    {
                        peça = new Image { Width = 78, Height = 78, Name = "torre,branco", Source = new Bitmap("C:/Users/User/Desktop/Projetos/C#/Avalonia/Xadrez/Assets/peças/wr.png"), Tag = $"x{x}y{y}" };
                        peça.PointerPressed += mover_peças;
                        quadradoContainer.Children.Add(peça);
                    }
                    if (x == 1 || x == 6)
                    {
                        peça = new Image { Width = 78, Height = 78, Name = "cavalo,branco", Source = new Bitmap("C:/Users/User/Desktop/Projetos/C#/Avalonia/Xadrez/Assets/peças/wn.png"), Tag = $"x{x}y{y}" };
                        peça.PointerPressed += mover_peças;
                        quadradoContainer.Children.Add(peça);
                    }
                    if (x == 2 || x == 5)
                    {
                        peça = new Image { Width = 78, Height = 78, Name = "bispo,branco", Source = new Bitmap("C:/Users/User/Desktop/Projetos/C#/Avalonia/Xadrez/Assets/peças/wb.png"), Tag = $"x{x}y{y}" };
                        peça.PointerPressed += mover_peças;
                        quadradoContainer.Children.Add(peça);
                    }
                    if (x == 4)
                    {
                        peça = new Image { Width = 78, Height = 78, Name = "rainha,branco", Source = new Bitmap("C:/Users/User/Desktop/Projetos/C#/Avalonia/Xadrez/Assets/peças/wq.png"), Tag = $"x{x}y{y}" };
                        peça.PointerPressed += mover_peças;
                        quadradoContainer.Children.Add(peça);
                    }
                    if (x == 3)
                    {
                        peça = new Image { Width = 78, Height = 78, Name = "rei,branco", Source = new Bitmap("C:/Users/User/Desktop/Projetos/C#/Avalonia/Xadrez/Assets/peças/wk.png"), Tag = $"x{x}y{y}" };
                        peça.PointerPressed += mover_peças;
                        quadradoContainer.Children.Add(peça);
                    }
                }
                Canvas.SetLeft(quadradoContainer, x * 78);
                Canvas.SetTop(quadradoContainer, y * 78);
                colocal_colocar.Children.Add(quadradoContainer);
            }
        }
    }
}
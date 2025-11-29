using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using System;
using System.Linq;
using Avalonia.VisualTree;
using System.Threading.Tasks;
using Avalonia.OpenGL.Egl;

namespace Xadrez.Views;

public partial class MainWindow : Window
{
    private Image? peça;
    private String? ultimo_clickado;
    private String? Nomedessaporra;
    private bool tem = false;
    public MainWindow()
    {
        InitializeComponent();
        Creator_tabuleiro();
    }
    //ele vai ser usado para os rounds de que eles são e falar quem ganho
    public bool Rounds(object? sender, String tipo, String acabo, bool mudar)
    {
        //tudo bem não vai explodir pelo menos não aqui
        String quem = texto_para_ver_quem_joga.Text.Substring(15);
        if (acabo == "não")
        {
            if (mudar == true)
            {
                if (quem == "Branco")
                {
                    texto_para_ver_quem_joga.Text = "Vez do jogador Preto";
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
    public void mover_peças(object? sender, PointerPressedEventArgs e)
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
                bool pode_mover_ou_não = Rounds(sender, test.Name.Split(",")[1], "não", false);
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
                                    if (tem)
                                    {
                                        Rounds(sender, imagens.Name.Split(",")[1], "sim", false);
                                    }
                                    else
                                    {
                                        Rounds(sender, imagens.Name.Split(",")[1], "não", true);
                                    }
                                    imagens.Tag = $"{oi.Name}";
                                    Canvas.Children.Add(imagens);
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
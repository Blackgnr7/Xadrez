import copy

class peças():
    def tipo_da_peça(tabuleiro, nome_da_peça, posição, tipo_da_peça):
        tabuleiro_com_as_jogados = []
        jogada_da_peça = []
        x = int(posição[1:2])
        y = int(posição[3:])
        if(nome_da_peça == "peão"):
            pode = True
            ja_foi_1 = False
            for i in range(5):
                novotabuleiro = copy.deepcopy(tabuleiro)
                altura = len(novotabuleiro)
                largura = len(novotabuleiro[0])
                if(y == 1 and ja_foi_1 == False):
                    if(0 <= y + 1 < altura and 0 <= x+1 < largura and pode):
                        if novotabuleiro[y+1][x+1] <= -1:
                            novotabuleiro[y][x] = 0
                            novotabuleiro[y+1][x+1] = tipo_da_peça
                            pode =  not pode
                            if(novotabuleiro == tabuleiro):
                                pass
                            else:
                                jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x+1}y{y+1}")
                                tabuleiro_com_as_jogados.append(novotabuleiro)
                            continue
                    if(0 <= y + 1 < altura and 0 <= x-1 < largura and pode):
                        if novotabuleiro[y+1][x-1] <= -1:
                            novotabuleiro[y][x] = 0
                            novotabuleiro[y+1][x-1] = tipo_da_peça
                            pode =  not pode
                            if(novotabuleiro == tabuleiro):
                                pass
                            else:
                                jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x-1}y{y+1}")
                                tabuleiro_com_as_jogados.append(novotabuleiro)
                            continue
                    if(novotabuleiro[y+2][x] is not None and novotabuleiro[y+2][x] == 0 and novotabuleiro[y+1][x] == 0): 
                        novotabuleiro[y][x] = 0
                        novotabuleiro[y+2][x] = tipo_da_peça
                    else:
                        pass
                    if(novotabuleiro == tabuleiro):
                        pass
                    else:
                        jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x}y{y+2}")
                        tabuleiro_com_as_jogados.append(novotabuleiro)
                    ja_foi_1 = not ja_foi_1
                else:
                    if(0 <= y + 1 < altura and 0 <= x+1 < largura and pode):
                        if novotabuleiro[y+1][x+1] <= -1:
                            novotabuleiro[y][x] = 0
                            novotabuleiro[y+1][x+1] = tipo_da_peça
                            pode =  not pode
                            if(novotabuleiro == tabuleiro):
                                pass
                            else:
                                jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x+1}y{y+1}")
                                tabuleiro_com_as_jogados.append(novotabuleiro)
                            continue
                    if(0 <= y + 1 < altura and 0 <= x-1 < largura and pode):
                        if novotabuleiro[y+1][x-1] <= -1:
                            novotabuleiro[y][x] = 0
                            novotabuleiro[y+1][x-1] = tipo_da_peça
                            pode =  not pode
                            if(novotabuleiro == tabuleiro):
                                pass
                            else:
                                jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x-1}y{y+1}")
                                tabuleiro_com_as_jogados.append(novotabuleiro)
                            continue
                    if(novotabuleiro[y+1][x] is not None and novotabuleiro[y+1][x] == 0):
                        novotabuleiro[y][x] = 0
                        novotabuleiro[y+1][x] = tipo_da_peça
                    else:
                        pass
                    if(novotabuleiro == tabuleiro):
                        pass
                    else:
                        jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x}y{y+1}")
                        tabuleiro_com_as_jogados.append(novotabuleiro)
                    break
            return tabuleiro_com_as_jogados, jogada_da_peça

        if(nome_da_peça == "cavalo"):
            i = 1
            while True:
                novotabuleiro = copy.deepcopy(tabuleiro)
                altura = len(novotabuleiro)
                largura = len(novotabuleiro[0])
                if(i == 1):
                    if 0 <= y + 2 < altura and 0 <= x-1 < largura:
                        if(novotabuleiro[y+2][x-1] is not None and novotabuleiro[y+2][x-1] < 1):
                            novotabuleiro[y][x] = 0
                            novotabuleiro[y+2][x-1] = tipo_da_peça
                    if(novotabuleiro == tabuleiro):
                        pass
                    else:
                        jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x-1}y{y+2}")
                        tabuleiro_com_as_jogados.append(novotabuleiro)
                if(i == 2):
                    if 0 <= y + 2 < altura and 0 <= x + 1 < largura:
                        if(novotabuleiro[y+2][x+1] is not None and novotabuleiro[y+2][x+1] < 1):
                            novotabuleiro[y][x] = 0
                            novotabuleiro[y+2][x+1] = tipo_da_peça
                    if(novotabuleiro == tabuleiro):
                        pass
                    else:
                        jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x+1}y{y+2}")
                        tabuleiro_com_as_jogados.append(novotabuleiro)
                if(i == 3):
                    if 0 <= y + 1 < altura and 0 <= x + 2 < largura:
                        if(novotabuleiro[y+1][x+2] is not None and novotabuleiro[y+1][x+2] < 1):
                            novotabuleiro[y][x] = 0
                            novotabuleiro[y+1][x+2] = tipo_da_peça
                    if(novotabuleiro == tabuleiro):
                        pass
                    else:
                        jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x+2}y{y+1}")
                        tabuleiro_com_as_jogados.append(novotabuleiro)
                if(i == 4):
                    if 0 <= y - 1 < altura and 0 <= x + 2 < largura:
                        if(novotabuleiro[y-1][x+2] is not None and novotabuleiro[y-1][x+2] < 1):
                            novotabuleiro[y][x] = 0
                            novotabuleiro[y-1][x+2] = tipo_da_peça
                    if(novotabuleiro == tabuleiro):
                        pass
                    else:
                        jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x+2}y{y-1}")
                        tabuleiro_com_as_jogados.append(novotabuleiro)
                if(i == 5):
                    if 0 <= y - 1 < altura and 0 <= x - 2 < largura:
                        if(novotabuleiro[y-1][x-2] is not None and novotabuleiro[y-1][x-2] < 1):
                            novotabuleiro[y][x] = 0
                            novotabuleiro[y-1][x-2] = tipo_da_peça
                    if(novotabuleiro == tabuleiro):
                        pass
                    else:
                        jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x-1}y{y-2}")
                        tabuleiro_com_as_jogados.append(novotabuleiro)
                if(i == 6):
                    if 0 <= y + 1 < altura and 0 <= x - 2 < largura:
                        if(novotabuleiro[y+1][x-2] is not None and novotabuleiro[y+1][x-2] < 1):
                            novotabuleiro[y][x] = 0
                            novotabuleiro[y+1][x-2] = tipo_da_peça
                    if(novotabuleiro == tabuleiro):
                        pass
                    else:
                        jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x-2}y{y+1}")
                        tabuleiro_com_as_jogados.append(novotabuleiro)
                if(i == 7):
                    if 0 <= y - 2 < altura and 0 <= x - 1 < largura:
                        if(novotabuleiro[y-2][x-1] is not None and novotabuleiro[y-2][x-1] < 1):
                            novotabuleiro[y][x] = 0
                            novotabuleiro[y-2][x-1] = tipo_da_peça
                    if(novotabuleiro == tabuleiro):
                        pass
                    else:
                        jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x-1}y{y-2}")
                        tabuleiro_com_as_jogados.append(novotabuleiro)
                if(i == 8):
                    if 0 <= y - 2 < altura and 0 <= x + 1 < largura:
                        if(novotabuleiro[y-2][x+1] is not None and novotabuleiro[y-2][x+1] < 1):
                            novotabuleiro[y][x] = 0
                            novotabuleiro[y-2][x+1] = tipo_da_peça
                    if(novotabuleiro == tabuleiro):
                        pass
                    else:
                        jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x+1}y{y-2}")
                        tabuleiro_com_as_jogados.append(novotabuleiro)
                    break
                i+=1
            return tabuleiro_com_as_jogados, jogada_da_peça
        if(nome_da_peça == "bispo"):
            pode = True
            for i in range(1,9):
                novotabuleiro = copy.deepcopy(tabuleiro)
                altura = len(novotabuleiro)
                largura = len(novotabuleiro[0])
                if 0 <= y + i < altura and 0 <= x + i < largura and 0 <= y + 1 < altura and 0 <= x + 1 < largura:
                    if(novotabuleiro[y+i][x+i] is not None and novotabuleiro[y+i][x+i] < 1 and pode):
                        novotabuleiro[y][x] = 0
                        if(novotabuleiro[y+i][x+i] < 0):
                            novotabuleiro[y+i][x+i] = tipo_da_peça
                            pode = not pode
                        else:
                            novotabuleiro[y+i][x+i] = tipo_da_peça
                        if(novotabuleiro == tabuleiro):
                            pass
                        else:
                            jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x+i}y{y+i}")
                            tabuleiro_com_as_jogados.append(novotabuleiro)
                    else:
                        pode = not pode
                        break
            for i in range(1,9):
                novotabuleiro = copy.deepcopy(tabuleiro)
                altura = len(novotabuleiro)
                largura = len(novotabuleiro[0])
                if 0 <= y + i < altura and 0 <= x - i < largura and 0 <= y + 1 < altura and 0 <= x - 1 < largura:
                    if(novotabuleiro[y+i][x-i] is not None and novotabuleiro[y+i][x-i] < 1 and pode):
                        novotabuleiro[y][x] = 0
                        if(novotabuleiro[y+i][x-i] < 0):
                            novotabuleiro[y+i][x-i] = tipo_da_peça
                            pode = not pode
                        else:
                            novotabuleiro[y+i][x-i] = tipo_da_peça
                        if(novotabuleiro == tabuleiro):
                            pass
                        else:
                            jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x-i}y{y+i}")
                            tabuleiro_com_as_jogados.append(novotabuleiro)
                            continue
                    else:
                        pode = not pode
                        break
            for i in range(1,9):
                novotabuleiro = copy.deepcopy(tabuleiro)
                altura = len(novotabuleiro)
                largura = len(novotabuleiro[0])
                if 0 <= y - i < altura and 0 <= x + i < largura and 0 <= y - 1 < altura and 0 <= x + 1 < largura:
                    if(novotabuleiro[y-i][x+i] is not None and novotabuleiro[y-i][x+i] < 1 and pode):
                        novotabuleiro[y][x] = 0
                        if(novotabuleiro[y-i][x+i] < 0):
                            novotabuleiro[y-i][x+i] = tipo_da_peça
                            pode = not pode
                        else:
                            novotabuleiro[y-i][x+i] = tipo_da_peça
                        if(novotabuleiro == tabuleiro):
                            pass
                        else:
                            jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x+i}y{y-i}")
                            tabuleiro_com_as_jogados.append(novotabuleiro)
                            continue
                    else:
                        break
            for i in range(1,9):
                novotabuleiro = copy.deepcopy(tabuleiro)
                altura = len(novotabuleiro)
                largura = len(novotabuleiro[0])
                if 0 <= y - i < altura and 0 <= x - i < largura and 0 <= y - 1 < altura and 0 <= x - 1 < largura:
                    if(novotabuleiro[y-i][x-i] is not None and novotabuleiro[y-1][x-1] < 1 and pode):
                        novotabuleiro[y][x] = 0
                        if(novotabuleiro[y-i][x-i] < 0):
                            novotabuleiro[y-i][x-i] = tipo_da_peça
                            pode = not pode
                        else:
                            novotabuleiro[y-i][x-i] = tipo_da_peça
                        if(novotabuleiro == tabuleiro):
                            pass
                        else:
                            jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x-i}y{y-i}")
                            tabuleiro_com_as_jogados.append(novotabuleiro)
                            continue
                    else:
                        break
            return tabuleiro_com_as_jogados, jogada_da_peça
        if(nome_da_peça == "torre"):
            pode = True
            for i in range(1,9):
                novotabuleiro = copy.deepcopy(tabuleiro)
                altura = len(novotabuleiro)
                largura = len(novotabuleiro[0])
                if 0 <= y + i < altura and 0 <= x < largura and 0 <= y < altura and 0 <= x < largura:
                    if(novotabuleiro[y+i][x] is not None and novotabuleiro[y+i][x] < 1 and pode):
                        novotabuleiro[y][x] = 0
                        if(novotabuleiro[y+i][x] < 0):
                            novotabuleiro[y+i][x] = tipo_da_peça
                            pode = not pode
                        else:
                            novotabuleiro[y+i][x] = tipo_da_peça
                        if(novotabuleiro == tabuleiro):
                            pass
                        else:
                            jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x}y{y+i}")
                            tabuleiro_com_as_jogados.append(novotabuleiro)
                    else:
                        pode = not pode
                        break
            for i in range(1,9):
                novotabuleiro = copy.deepcopy(tabuleiro)
                altura = len(novotabuleiro)
                largura = len(novotabuleiro[0])
                if 0 <= y < altura and 0 <= x + i < largura and 0 <= y< altura and 0 <= x + 1 < largura:
                    if(novotabuleiro[y][x+i] is not None and novotabuleiro[y][x+i] < 1 and pode):
                        novotabuleiro[y][x] = 0
                        if(novotabuleiro[y][x+1]):
                            novotabuleiro[y][x+i] = tipo_da_peça
                            pode = not pode
                        else:
                            novotabuleiro[y][x+i] = tipo_da_peça
                        if(novotabuleiro == tabuleiro):
                            pass
                        else:
                            jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x+i}y{y}")
                            tabuleiro_com_as_jogados.append(novotabuleiro)
                            continue
                    else:
                        pode = not pode
                        break
            for i in range(1,9):
                novotabuleiro = copy.deepcopy(tabuleiro)
                altura = len(novotabuleiro)
                largura = len(novotabuleiro[0])
                if 0 <= y - i < altura and 0 <= x < largura and 0 <= y - 1 < altura and 0 <= x  < largura:
                    if(novotabuleiro[y-i][x] is not None and novotabuleiro[y-i][x] < 1 and pode):
                        novotabuleiro[y][x] = 0
                        if(novotabuleiro[y-1][x] < 0):
                            novotabuleiro[y-i][x] = tipo_da_peça
                            pode = not pode
                        else:
                            novotabuleiro[y-i][x] = tipo_da_peça
                        if(novotabuleiro == tabuleiro):
                            pass
                        else:
                            jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x}y{y-i}")
                            tabuleiro_com_as_jogados.append(novotabuleiro)
                            continue
                    else:
                        break
            for i in range(1,9):
                novotabuleiro = copy.deepcopy(tabuleiro)
                altura = len(novotabuleiro)
                largura = len(novotabuleiro[0])
                if 0 <= y < altura and 0 <= x - i < largura and 0 <= y < altura and 0 <= x - 1 < largura:
                    if(novotabuleiro[y][x-i] is not None and novotabuleiro[y][x-1] < 1 and pode):
                        novotabuleiro[y][x] = 0
                        if(novotabuleiro[y][x-i] < 0):
                            novotabuleiro[y][x-i] = tipo_da_peça
                            pode = not pode
                        else:
                            novotabuleiro[y][x-i] = tipo_da_peça
                        if(novotabuleiro == tabuleiro):
                            pass
                        else:
                            jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x-i}y{y}")
                            tabuleiro_com_as_jogados.append(novotabuleiro)
                            continue
                    else:
                        break
            return tabuleiro_com_as_jogados, jogada_da_peça
        if(nome_da_peça == "rainha"):
            pode = True
            for i in range(1,9):
                novotabuleiro = copy.deepcopy(tabuleiro)
                altura = len(novotabuleiro)
                largura = len(novotabuleiro[0])
                if 0 <= y + i < altura and 0 <= x < largura and 0 <= y < altura and 0 <= x < largura:
                    if(novotabuleiro[y+i][x] is not None and novotabuleiro[y+i][x] < 1 and pode):
                        novotabuleiro[y][x] = 0
                        if(novotabuleiro[y+i][x] < 0):
                            novotabuleiro[y+i][x] = tipo_da_peça
                            pode = not pode
                        else:
                            novotabuleiro[y+i][x] = tipo_da_peça
                        if(novotabuleiro == tabuleiro):
                            pass
                        else:
                            jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x}y{y+i}")
                            tabuleiro_com_as_jogados.append(novotabuleiro)
                    else:
                        pode = not pode
                        break
            for i in range(1,9):
                novotabuleiro = copy.deepcopy(tabuleiro)
                altura = len(novotabuleiro)
                largura = len(novotabuleiro[0])
                if 0 <= y < altura and 0 <= x + i < largura and 0 <= y< altura and 0 <= x + 1 < largura:
                    if(novotabuleiro[y][x+i] is not None and novotabuleiro[y][x+i] < 1 and pode):
                        novotabuleiro[y][x] = 0
                        if(novotabuleiro[y][x+1]):
                            novotabuleiro[y][x+i] = tipo_da_peça
                            pode = not pode
                        else:
                            novotabuleiro[y][x+i] = tipo_da_peça
                        if(novotabuleiro == tabuleiro):
                            pass
                        else:
                            jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x+i}y{y}")
                            tabuleiro_com_as_jogados.append(novotabuleiro)
                            continue
                    else:
                        pode = not pode
                        break
            for i in range(1,9):
                novotabuleiro = copy.deepcopy(tabuleiro)
                altura = len(novotabuleiro)
                largura = len(novotabuleiro[0])
                if 0 <= y - i < altura and 0 <= x < largura and 0 <= y - 1 < altura and 0 <= x < largura:
                    if(novotabuleiro[y-i][x] is not None and novotabuleiro[y-i][x] < 1 and pode):
                        novotabuleiro[y][x] = 0
                        if(novotabuleiro[y-1][x] < 0):
                            novotabuleiro[y-i][x] = tipo_da_peça
                            pode = not pode
                        else:
                            novotabuleiro[y-i][x] = tipo_da_peça
                        if(novotabuleiro == tabuleiro):
                            pass
                        else:
                            jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x}y{y-i}")
                            tabuleiro_com_as_jogados.append(novotabuleiro)
                            continue
                    else:
                        break
            for i in range(1,9):
                novotabuleiro = copy.deepcopy(tabuleiro)
                altura = len(novotabuleiro)
                largura = len(novotabuleiro[0])
                if 0 <= y < altura and 0 <= x - i < largura and 0 <= y < altura and 0 <= x - 1 < largura:
                    if(novotabuleiro[y][x-i] is not None and novotabuleiro[y][x-1] < 1 and pode):
                        novotabuleiro[y][x] = 0
                        if(novotabuleiro[y][x-i] < 0):
                            novotabuleiro[y][x-i] = tipo_da_peça
                            pode = not pode
                        else:
                            novotabuleiro[y][x-i] = tipo_da_peça
                        if(novotabuleiro == tabuleiro):
                            pass
                        else:
                            jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x-i}y{y}")
                            tabuleiro_com_as_jogados.append(novotabuleiro)
                            continue
                    else:
                        break
            for i in range(1,9):
                novotabuleiro = copy.deepcopy(tabuleiro)
                altura = len(novotabuleiro)
                largura = len(novotabuleiro[0])
                if 0 <= y + i < altura and 0 <= x + i < largura and 0 <= y + 1 < altura and 0 <= x + 1 < largura:
                    if(novotabuleiro[y+i][x+i] is not None and novotabuleiro[y+i][x+i] < 1 and pode):
                        novotabuleiro[y][x] = 0
                        if(novotabuleiro[y+i][x+i] < 0):
                            novotabuleiro[y+i][x+i] = tipo_da_peça
                            pode = not pode
                        else:
                            novotabuleiro[y+i][x+i] = tipo_da_peça
                        if(novotabuleiro == tabuleiro):
                            pass
                        else:
                            jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x+i}y{y+i}")
                            tabuleiro_com_as_jogados.append(novotabuleiro)
                    else:
                        pode = not pode
                        break
            for i in range(1,9):
                novotabuleiro = copy.deepcopy(tabuleiro)
                altura = len(novotabuleiro)
                largura = len(novotabuleiro[0])
                if 0 <= y + i < altura and 0 <= x - i < largura and 0 <= y + 1 < altura and 0 <= x - 1 < largura:
                    if(novotabuleiro[y+i][x-i] is not None and novotabuleiro[y+i][x-i] < 1 and pode):
                        novotabuleiro[y][x] = 0
                        if(novotabuleiro[y+i][x-i] < 0):
                            novotabuleiro[y+i][x-i] = tipo_da_peça
                            pode = not pode
                        else:
                            novotabuleiro[y+i][x-i] = tipo_da_peça
                        if(novotabuleiro == tabuleiro):
                            pass
                        else:
                            jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x-i}y{y+i}")
                            tabuleiro_com_as_jogados.append(novotabuleiro)
                            continue
                    else:
                        pode = not pode
                        break
            for i in range(1,9):
                novotabuleiro = copy.deepcopy(tabuleiro)
                altura = len(novotabuleiro)
                largura = len(novotabuleiro[0])
                if 0 <= y - i < altura and 0 <= x + i < largura and 0 <= y - 1 < altura and 0 <= x + 1 < largura:
                    if(novotabuleiro[y-i][x+i] is not None and novotabuleiro[y-i][x+i] < 1 and pode):
                        novotabuleiro[y][x] = 0
                        if(novotabuleiro[y-i][x+i] < 0):
                            novotabuleiro[y-i][x+i] = tipo_da_peça
                            pode = not pode
                        else:
                            novotabuleiro[y-i][x+i] = tipo_da_peça
                        if(novotabuleiro == tabuleiro):
                            pass
                        else:
                            jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x+i}y{y-i}")
                            tabuleiro_com_as_jogados.append(novotabuleiro)
                            continue
                    else:
                        break
            for i in range(1,9):
                novotabuleiro = copy.deepcopy(tabuleiro)
                altura = len(novotabuleiro)
                largura = len(novotabuleiro[0])
                if 0 <= y - i < altura and 0 <= x - i < largura and 0 <= y - 1 < altura and 0 <= x - 1 < largura:
                    if(novotabuleiro[y-i][x-i] is not None and novotabuleiro[y-1][x-1] < 1 and pode):
                        novotabuleiro[y][x] = 0
                        if(novotabuleiro[y-i][x-i] < 0):
                            novotabuleiro[y-i][x-i] = tipo_da_peça
                            pode = not pode
                        else:
                            novotabuleiro[y-i][x-i] = tipo_da_peça
                        if(novotabuleiro == tabuleiro):
                            pass
                        else:
                            jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x-i}y{y-i}")
                            tabuleiro_com_as_jogados.append(novotabuleiro)
                            continue
                    else:
                        break
            return tabuleiro_com_as_jogados, jogada_da_peça
        if(nome_da_peça == "rei"):
            for i in range(1,9):
                novotabuleiro = copy.deepcopy(tabuleiro)
                altura = len(novotabuleiro)
                largura = len(novotabuleiro[0])
                if(i == 1):
                    if 0 <= y + 1 < altura and 0 <= x < largura:
                        if(novotabuleiro[y+1][x] is not None and novotabuleiro[y+1][x] < 1):
                            novotabuleiro[y][x] = 0
                            novotabuleiro[y+1][x] = tipo_da_peça
                    if(novotabuleiro == tabuleiro):
                        pass
                    else:
                        jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x}y{y+1}")
                        tabuleiro_com_as_jogados.append(novotabuleiro)
                if(i == 2):
                    if 0 <= y + 1 < altura and 0 <= x+1 < largura:
                        if(novotabuleiro[y+1][x+1] is not None and novotabuleiro[y+1][x+1] < 1):
                            novotabuleiro[y][x] = 0
                            novotabuleiro[y+1][x+1] = tipo_da_peça
                    if(novotabuleiro == tabuleiro):
                        pass
                    else:
                        jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x+1}y{y+1}")
                        tabuleiro_com_as_jogados.append(novotabuleiro)
                if(i == 3):
                    if 0 <= y + 1 < altura and 0 <= x-1 < largura:
                        if(novotabuleiro[y+1][x-1] is not None and novotabuleiro[y+1][x-1] < 1):
                            novotabuleiro[y][x] = 0
                            novotabuleiro[y+1][x-1] = tipo_da_peça
                    if(novotabuleiro == tabuleiro):
                        pass
                    else:
                        jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x-1}y{y+1}")
                        tabuleiro_com_as_jogados.append(novotabuleiro)
                if(i == 4):
                    if 0 <= y < altura and 0 <= x-1 < largura:
                        if(novotabuleiro[y][x-1] is not None and novotabuleiro[y][x-1] < 1):
                            novotabuleiro[y][x] = 0
                            novotabuleiro[y][x-1] = tipo_da_peça
                    if(novotabuleiro == tabuleiro):
                        pass
                    else:
                        jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x-1}y{y}")
                        tabuleiro_com_as_jogados.append(novotabuleiro)
                if(i == 5):
                    if 0 <= y < altura and 0 <= x+1 < largura:
                        if(novotabuleiro[y][x+1] is not None and novotabuleiro[y][x+1] < 1):
                            novotabuleiro[y][x] = 0
                            novotabuleiro[y][x+1] = tipo_da_peça
                    if(novotabuleiro == tabuleiro):
                        pass
                    else:
                        jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x+1}y{y}")
                        tabuleiro_com_as_jogados.append(novotabuleiro)
                if(i == 6):
                    if 0 <= y-1 < altura and 0 <= x+1 < largura:
                        if(novotabuleiro[y-1][x+1] is not None and novotabuleiro[y-1][x+1] < 1):
                            novotabuleiro[y][x] = 0
                            novotabuleiro[y-1][x+1] = tipo_da_peça
                    if(novotabuleiro == tabuleiro):
                        pass
                    else:
                        jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x+1}y{y-1}")
                        tabuleiro_com_as_jogados.append(novotabuleiro)
                if(i == 7):
                    if 0 <= y-1 < altura and 0 <= x-1 < largura:
                        if(novotabuleiro[y-1][x-1] is not None and novotabuleiro[y-1][x-1] < 1):
                            novotabuleiro[y][x] = 0
                            novotabuleiro[y-1][x-1] = tipo_da_peça
                    if(novotabuleiro == tabuleiro):
                        pass
                    else:
                        jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x-1}y{y-1}")
                        tabuleiro_com_as_jogados.append(novotabuleiro)
                if(i == 8):
                    if 0 <= y-1 < altura and 0 <= x < largura:
                        if(novotabuleiro[y-1][x] is not None and novotabuleiro[y-1][x] < 1):
                            novotabuleiro[y][x] = 0
                            novotabuleiro[y-1][x] = tipo_da_peça
                    if(novotabuleiro == tabuleiro):
                        pass
                    else:
                        jogada_da_peça.append(f"{nome_da_peça},x{x}y{y} to x{x}y{y-1}")
                        tabuleiro_com_as_jogados.append(novotabuleiro)
                    break
            return tabuleiro_com_as_jogados, jogada_da_peça
        return None
from moves_posiveis_chess import peças

""" usado para culcular o compa e mostrar qual é boa e qual é ruim """
def calcular_o_compo(Tabuleiro):
    tabuleiro_para_udar = Tabuleiro
    valor_do_tabuleiro = 0
    for i in range(8):
        for j in range(8):
            numero_da_casa = tabuleiro_para_udar[i][j]
            valor_do_tabuleiro += numero_da_casa 
    return valor_do_tabuleiro

"""usado para calcular todas as peças e que retornar o nome da peça e todos as possiveis jogadas"""
def Todas_as_possiveis_jogadas(Tabuleiro): 
    combinações = []

    Tabuleiro = dict(enumerate(Tabuleiro))

    jogadas_das_combinações = []
    possiveis = [1, 2, 3, 4, 5,6]
    para_possiveis = ["peão", "cavalo", "bispo", "torre", "rainha", "rei"]

    for i in range(8):
        for j in range(8):
            numero_na_casa = Tabuleiro[i]
            numero_na_casa2 = numero_na_casa[j]
            if numero_na_casa2 in possiveis:
                posicao_achada = possiveis.index(numero_na_casa2)
                nome_da_peca = para_possiveis[posicao_achada]
                todas = peças.tipo_da_peça(Tabuleiro, nome_da_peca, f"x{j}y{i}", numero_na_casa2)
                if(todas[0] == []):
                    pass
                else:
                    for combinações_dois_jogos in todas[0]:
                        combinações.append(combinações_dois_jogos)
                    for jogodas_combinações_dos_jogos in todas[1]:
                        jogadas_das_combinações.append(jogodas_combinações_dos_jogos)
    return combinações, jogadas_das_combinações


""" usado para ver qual é a melhor pontução de todas em todas as jogadas possiveis """
def Resultado_da_melhor_jogada(Tabuleiro):
    best_valor = -float('inf')
    best_movimento = None
    jogadas_possiveis, jogada_das_jogadoas_possiveis = Todas_as_possiveis_jogadas(Tabuleiro=Tabuleiro)
    for jogada in jogadas_possiveis:
        valor_da_jogada = calcular_o_compo(Tabuleiro=jogada)
        if(best_valor < valor_da_jogada):
            best_valor = valor_da_jogada
            numero = jogadas_possiveis.index(jogada)
            best_movimento = jogada_das_jogadoas_possiveis[numero]
        else:
            continue
    return best_movimento   


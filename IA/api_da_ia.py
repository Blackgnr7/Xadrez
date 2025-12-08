from flask import Flask, request, jsonify
import decisão_da_IA
import numpy as np

app = Flask(__name__)

""" usado para decidir oq a IA vai fazer """
def decisão(tabuleiro_do_chess): 
    Final = decisão_da_IA.Resultado_da_melhor_jogada(Tabuleiro=tabuleiro_do_chess) 
    print(Final)
    return Final


""" vai ser usado para o api que recebe o tabuleiro e depois enviar o tabuleiro para o def logo a cima e envia a decisão da IA """
@app.route("/IA_Final", methods=['POST'])
def pegar_minimap():
    minimap = []
    dados_usuario = request.get_json()
    if(not dados_usuario):
        return jsonify({"status": "falho"})
    else:
        for i in range(8):
            minimap.append(dados_usuario[i]) 
        resultado = decisão(minimap)
        return jsonify({"status": "sucesso", "Decisao": resultado})

if(__name__ == "__main__"):
    app.run(debug=True)
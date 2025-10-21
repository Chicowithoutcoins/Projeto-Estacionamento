# Estacionamento (Lab .NET)

Projeto simples de console para gerenciar veículos de um estacionamento. Permite cadastrar, remover e listar veículos. Ideal para exercício de lógica, POO e uso básico do .NET.

## Descrição
O sistema mantém uma lista de veículos (Modelo + Placa), persiste em arquivo e fornece um menu interativo no console para:
- Adicionar veículo (pede modelo e placa)
- Remover veículo (por placa)
- Listar veículos (formato: `Modelo -> Placa`)

Base do desafio: https://github.com/digitalinnovationone/trilha-net-fundamentos-desafio

## Tecnologias
- .NET 9.0 (Console App)
- C#

## Como executar (Windows)
No terminal (PowerShell) na raiz do projeto ou use os comandos abaixo:

Construir:
````powershell
dotnet build "C:\Users\User\Desktop\Projeto DIO\Estacionamento\Estacionamento\Estacionamento.csproj"

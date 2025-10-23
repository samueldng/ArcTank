# ArcTank - Legends - Game Design Document

## Visão Geral

### Nome do Jogo
ArcTank - Legends

### Gênero
- Turn-Based Artillery (física 2.5D)
- PvP Online e Local
- Estratégia Casual + Competitiva

### Plataformas
- Android e iOS (com export futuro para WebGL)

### Público-Alvo
Jogadores casuais e competitivos de 13-35 anos que gostam de jogos estratégicos e de habilidade.

### Proposta de Valor
Uma experiência de jogo de tanques moderna com mecânicas intuitivas de slingshot, combinação estratégica de itens e competição saudável em batalhas PvP.

## Mecânicas Principais

### Sistema de Controle
- Controle por toque "arrastar e soltar" (slingshot)
- Linha de mira preditiva que mostra a trajetória do projétil
- Sistema de força e ângulo visualizado na interface

### Física e Ambiente
- Sistema de física 2D com gravidade e vento
- Cenários parcialmente destrutíveis
- Diferentes tipos de terreno com propriedades variadas

### Sistema de Turnos
- Turnos alternados entre jogadores
- Tempo limite por turno
- Sistema de preparação antes do disparo

## Progressão e Sistema de Itens

### Tipos de Item
- Armas (dano, alcance, efeitos especiais)
- Peças do tanque (blindagem, motor, mira)
- Itens cosméticos (skins, efeitos visuais)
- Consumíveis (potenciadores temporários)

### Raridades
1. Comum
2. Raro
3. Épico
4. Lendário
5. Artefato

### Sistema de Crafting
- Combinação de itens para criar novos
- Melhoria de equipamentos
- Desmontagem de itens para recursos

## Monetização

### Fontes de Receita
- Venda de itens cosméticos raros
- Passes sazonais com recompensas progressivas
- Marketplace entre jogadores com taxa de transação
- Caixas de loot com probabilidades transparentes

### Moedas
- Ouro (moeda principal, ganha no jogo)
- Gemas (moeda premium, compra com dinheiro real)

## Estrutura do Projeto Unity

### Cenas
1. MainMenu - interface e login
2. BattleScene - mapa principal, física e turnos
3. InventoryScene - gerenciamento de armas e skins
4. StoreScene - loja e marketplace

### Scripts Principais
- SlingshotController.cs - controla arraste, mira e lançamento
- Projectile.cs - física e efeitos de impacto
- PlayerTurnManager.cs - alternância de turnos
- ItemSystem.cs - inventário e raridades
- EconomyManager.cs - integração com PlayFab
- NetworkManager.cs - integração com Photon ou Nakama

### Prefabs Base
- PlayerTank
- Projectile
- UI_AimLine
- TerrainDestructible

## MVP Inicial

### Funcionalidades Núcleo
1. Gameplay local 1v1 (turnos com "drag & release")
2. Física funcional com trajetória curva
3. Interface mínima (botão de fim de turno, HUD de força e ângulo)
4. Sistema de loot simples (baú de itens aleatórios)
5. Loja de skins cosméticas com moeda virtual
6. Persistência local ou via Firebase

## Tecnologias

### Engine
Unity 6 LTS (C#)

### Rede / Multiplayer
Photon Fusion ou Nakama

### Backend e LiveOps
PlayFab (Azure) para economia, login e catálogo de itens
Firebase para autenticação e push notifications

### Banco de Dados
PlayFab CloudScript + Firestore

### Ferramentas de Build
Mobile: Gradle (Android), Xcode (iOS)
CI/CD: GitHub Actions + Unity Cloud Build
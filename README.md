<div align="center">

<img src="app_icon.svg" alt="PC Booster Pro Logo" width="84" height="84" />

# PC Booster Pro

**Otimizador Universal de Windows, Jogos, CS2 & Hardware — Apple Liquid Glass Edition**

![Versão](https://img.shields.io/badge/versão-2.0.0-F2F2F2?style=for-the-badge&labelColor=000000)
![Plataforma](https://img.shields.io/badge/Windows-10%20%2F%2011%20(64--bit)-BFBFBF?style=for-the-badge&labelColor=000000)
![Compatibilidade](https://img.shields.io/badge/Hardware-AMD%20%7C%20Intel%20%7C%20NVIDIA-8C8C8C?style=for-the-badge&labelColor=000000)
![Tecnologia](https://img.shields.io/badge/C%23%20%2F%20WPF-.NET%20Framework%204.x-404040?style=for-the-badge&labelColor=000000)

[**Baixar Instalador (Releases)**](https://github.com/jhonxtan/PC-Booster-Pro/releases/latest) • [**Recursos**](#-funcionalidades) • [**Instalação**](#-como-instalar) • [**Hardware**](#-compatibilidade-universal) • [**Changelog**](CHANGELOG.md)

</div>

---

## Sobre o Projeto

O **PC Booster Pro** é um aplicativo nativo para Windows (C# / WPF) sem dependências externas, projetado para extrair o máximo de desempenho, reduzir latência (*input lag*), melhorar *1% Low FPS* em jogos competitivos (com destaque para **Counter-Strike 2**) e manter o sistema limpo de arquivos temporários, caches corrompidos e restos de programas já desinstalados.

Todo o visual segue uma estética **Apple Liquid Glass minimalista**, construída em uma paleta monocromática sóbria e de alto contraste:

| Cor | Hex | Papel na Interface |
| --- | --- | --- |
| **Branco Puro** | `#F2F2F2` | Ações primárias, switches ativos, títulos e destaques |
| **Prata** | `#BFBFBF` | Textos secundários, ícones e reflexos de borda |
| **Cinza Neutro** | `#8C8C8C` | Legendas, metadados e indicadores sutis |
| **Grafite Translúcido** | `#404040` | Superfícies de vidro fosco, cards e controles |
| **Preto Obsidiana** | `#000000` | Fundo translúcido da janela e contraste de botões |

---

## Compatibilidade Universal

A plataforma detecta automaticamente o hardware real do computador via **WMI** e **Win32 API** (`powrprof.dll`, `user32.dll`), adaptando recomendações e ajustes sem depender do idioma do Windows:

| Componente | Suporte | Comportamento Inteligente |
| --- | --- | --- |
| **Processadores (CPU)** | **AMD** (Ryzen / Athlon) & **Intel** (Core / Ultra) | Calcula `-threads (núcleos + 1)` automaticamente e protege CPUs **Intel Híbridas (12ª–14ª gen)** para não conflitar com o *Intel Thread Director* |
| **Placas de Vídeo (GPU)** | **NVIDIA** (GTX / RTX), **AMD Radeon** & **Intel** | Limpa caches de shaders de todos os fabricantes, ativa `GpuPreference=2` e adapta o guia de vídeo/driver (*NVIDIA Reflex* ou *AMD Anti-Lag*) |
| **Monitores** | **Qualquer taxa (60 Hz a 360+ Hz)** | Consulta via Win32 `EnumDisplaySettings` a taxa máxima real do monitor e alerta somente se estiver rodando abaixo do máximo |
| **Armazenamento** | **SSD NVMe, SSD SATA & HDD** | Monitora ocupação real de volumes e executa `ReTrim` seguro em SSDs |
| **Sistema** | **Windows 10 & Windows 11 (64-bit)** | Roda com o `.NET Framework 4.x` nativo do Windows — zero runtimes extras |

---

## Funcionalidades

### 1. Visão Geral (Dashboard)
- Telemetria em tempo real de **CPU**, **Memória RAM**, **Disco C:** e **Processos ativos**.
- Anel de saúde do sistema, gráfico de ondas CPU/RAM e lista dos maiores consumidores reais de RAM.
- **Super Boost (1 clique):** libera memória standby (`EmptyWorkingSet`), renova cache DNS (`ipconfig /flushdns`), encerra launchers pesados em segundo plano e ativa o melhor plano de energia disponível.

### 2. Otimizador de Windows
- Leitura de status real (`● Otimizado` / `○ Padrão`) com opção de **Aplicar Selecionados** ou **Restaurar Padrão**:
  - Modo de Jogo do Windows (*Game Mode*)
  - Desativação da Xbox Game Bar e gravação em segundo plano (*Game DVR*)
  - Desativação de apps UWP em segundo plano
  - Redução de transparência acrílica e aceleração de menus (`MenuShowDelay = 10ms`)
  - Redução de telemetria, anúncios e sugestões do sistema
  - Precisão 1:1 de mouse (desativa aceleração do ponteiro)
  - Latência de rede (`NetworkThrottlingIndex`, Delivery Optimization P2P Off e DNS) `[Admin]`
  - Agendador multimídia **MMCSS** para jogos (`SystemResponsiveness = 0`, `GPU Priority = 8`) `[Admin]`
  - Fix **MPO (Multi-Plane Overlay)** `[Admin]`

### 3. Otimização de Jogos
- Detecção automática de jogos instalados (Steam, Riot e bibliotecas locais) + botão **+ Adicionar .exe** para forçar **GPU de Alto Desempenho** (`GpuPreference=2`) no DirectX.
- Botão rápido para aplicar o pacote gamer completo e iniciar o **CS2 com Boost**.

### 4. CS2 Pro Config
- **3 perfis prontos de `autoexec.cfg`:** *Competitivo Max FPS*, *Zero Stutter (1% Low)* e *Equilibrado Pro*.
- Editor integrado com **backup automático** (`autoexec.backup_*.cfg`) antes de sobrescrever.
- **Launch Options da Steam** calculadas dinamicamente para os núcleos reais da CPU (com alerta contra `-high`).
- Guia de vídeo in-game e driver adaptado automaticamente para **NVIDIA** ou **AMD Radeon**, além de limpeza rápida de cache de shaders.

### 5. Limpeza Profunda
Dividida em 3 módulos com análise real de espaço e seleção item a item:
- **Temporários:** `%TEMP%` recursivo, `Windows\Temp`, CrashDumps/WER, cache do Windows Update, Prefetch e Lixeira.
- **Caches:** Shaders **DirectX (`D3DSCache`)**, **AMD (`DxCache`, `GLCache`, `VkCache`)** e **NVIDIA (`DXCache`, `GLCache`, `NV_Cache`)**, navegadores (Chrome, Edge, Brave, Opera — sem apagar senhas, cookies ou favoritos), Discord, Steam, Epic Games, miniaturas e DNS.
- **Restos de Apps Removidos:** Scanner inteligente que cruza programas instalados no Registro e `Program Files` para localizar pastas órfãs em `AppData`/`ProgramData` *(desmarcadas por padrão para sua revisão)*, entradas de desinstalação quebradas e atalhos `.lnk` inválidos.

### 6. Meu Hardware (Controles Dedicados)
Switches deslizantes interativos com leitura instantânea via **API nativa Win32 (`powrprof.dll`)** e Registro:
- **CPU • Core Parking Off:** mantém 100% dos núcleos ativos no plano de energia atual para reduzir quedas de *1% Low*.
- **GPU • Economia PCI Express Off:** desativa ASPM no barramento PCIe evitando quedas de clock em GPUs AMD/NVIDIA.
- **GPU/DWM • Fix MPO `[Admin]`:** elimina stutters em Alt+Tab, travamentos em segundo monitor e telas pretas.
- **GPU • HAGS `[Admin]`:** ativa/desativa o Agendamento de GPU Acelerado por Hardware.
- **SSD • Executar ReTrim (C:):** otimiza blocos do SSD NVMe/SATA.
- **Seletor de Planos de Energia** e **Alerta Inteligente de Hz do Monitor**.

### 7. Processos & Boot
- Busca de processos em tempo real, finalização individual ou em lote de apps não-essenciais.
- Gerenciador de inicialização (`HKCU`, `HKLM` e pasta *Inicializar*) com remoção direta.

### 8. Ajustes
- Preferências persistentes salvas em `config.ini` (iniciar com o Windows, prioridade automática do CS2, ações do Super Boost) e atalhos rápidos do Windows.

---

## Como Instalar

### Opção 1 — Instalador Oficial (Recomendado)
1. Acesse a aba [**Releases**](https://github.com/jhonxtan/PC-Booster-Pro/releases/latest) e baixe **`PCBoosterPro_Setup.exe`**.
2. Execute o instalador e escolha os atalhos desejados.
3. O aplicativo será instalado em `%LOCALAPPDATA%\GameBoosterPro` e registrado automaticamente em **Painel de Controle → Programas e Recursos** e **Configurações → Aplicativos** (com desinstalador oficial `Uninstall.exe`).

### Opção 2 — Compilar direto do código-fonte
Não requer Visual Studio — basta ter Windows 10/11 (que já inclui o compilador `csc.exe` do .NET Framework 4.x):

```bat
git clone https://github.com/jhonxtan/PC-Booster-Pro.git
cd PC-Booster-Pro
Instalar_PC_Booster.bat
```

O script compila `GameBoosterPro.exe`, gera o instalador standalone `PCBoosterPro_Setup.exe` + `Uninstall.exe`, cria os atalhos e registra o programa no Painel de Controle.

---

## Segurança e Transparência

- **100% código-fonte aberto e auditável** em C# nativo, sem executáveis ocultos ou dependências de terceiros.
- **Alterações reversíveis:** todas as otimizações do Windows e controles de hardware podem ser restaurados ao padrão com um clique.
- **Backup automático:** o `autoexec.cfg` existente do CS2 sempre recebe backup com data/hora antes de qualquer modificação.
- **Limpeza segura:** navegadores mantêm logins, senhas e favoritos intactos; pastas órfãs de apps removidos exigem confirmação manual.
- **Privilégios sob demanda:** o app roda normalmente como usuário padrão e solicita elevação (*Modo Admin*) apenas quando você deseja alterar ajustes de kernel/sistema (`HKLM`, MMCSS, MPO, HAGS, TRIM).

---

## Estrutura do Repositório

```text
PC-Booster-Pro/
├── GameBoosterPro.cs          # Janela principal, tema Apple Liquid Glass, Dashboard e UI Helpers
├── ViewsExtra.cs              # Abas: Windows, Jogos, CS2 Pro, Limpeza Profunda, Hardware, Processos e Ajustes
├── SystemEngine.cs            # Motores nativos: WMI, Win32 PowrProf, Registro, Deep Cleaner e CS2
├── Setup.cs                   # Instalador standalone (PCBoosterPro_Setup.exe) e Desinstalador (Uninstall.exe)
├── Instalar_PC_Booster.bat    # Script de compilação, empacotamento do Setup e registro no Windows
├── Desinstalar_PC_Booster.bat # Atalho para o desinstalador oficial
├── app.ico / app_icon.svg     # Identidade visual do aplicativo
├── CHANGELOG.md               # Histórico de versões
└── LICENSE                    # Licença MIT
```

---

## Licença

Distribuído sob a licença **MIT**. Consulte o arquivo [LICENSE](LICENSE) para mais detalhes.

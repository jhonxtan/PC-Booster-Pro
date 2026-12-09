# Changelog

Todas as mudanças relevantes do **PC Booster Pro** são documentadas neste arquivo.

## [2.0.0] - 2026-12-08

### Adicionado
- **Visual Apple Liquid Glass:** redesign completo em paleta monocromática (`#F2F2F2`, `#BFBFBF`, `#8C8C8C`, `#404040`, `#000000`), janela translúcida com bordas de `22px`, switches estilo iOS/macOS, segmented controls e toast estilo Dynamic Island.
- **Instalador e Desinstalador Nativos (`Setup.cs`):** gera `PCBoosterPro_Setup.exe` (instalador standalone de arquivo único com recursos embutidos) e `Uninstall.exe`, com registro oficial em **Painel de Controle → Programas e Recursos** e **Configurações → Aplicativos**.
- **Suporte 100% Universal (AMD, Intel & NVIDIA):**
  - Detecção automática de CPU (incluindo identificação de CPUs Intel Híbridas 12ª–14ª gen), GPU, VRAM, RAM, volumes e taxa máxima real do monitor via Win32 `EnumDisplaySettings`.
  - Guias de CS2 adaptados automaticamente para **NVIDIA (Reflex + Painel NVIDIA)** ou **AMD Radeon (Anti-Lag + Adrenalin)** e cálculo dinâmico de `-threads`.
  - Limpeza de caches de shaders expandida para **DirectX**, **AMD (`DxCache/GLCache/VkCache`)** e **NVIDIA (`DXCache/GLCache/NV_Cache`)**.
- **Otimizador de Windows:** leitura real de status e toggle reversível para Game Mode, Game DVR, Apps UWP, Transparência/Menus, Telemetria, Mouse 1:1, Rede/DNS, MMCSS e MPO.
- **Limpeza Profunda:** arquivos temporários, caches de GPU/navegadores/launchers e scanner inteligente de restos de apps já desinstalados (pastas órfãs, entradas de registro quebradas e atalhos `.lnk` inválidos).
- **Controles Dedicados de Hardware Interativos:** switches com leitura e escrita instantânea via API nativa **Win32 `powrprof.dll`** (Core Parking Off, PCIe ASPM Off, Fix MPO, HAGS e SSD ReTrim).
- **Gerenciador de Processos & Inicialização:** busca em tempo real, encerramento de não-essenciais e controle de itens de boot (`HKCU`, `HKLM` e pasta Inicializar).
- **Preferências Persistentes (`config.ini`):** inicialização com o Windows e personalização do Super Boost.

### Corrigido
- Corrigido arrasto da janela borderless (`WindowStyle.None`) com suporte a duplo-clique para maximizar sem cobrir a barra de tarefas e restauração proporcional ao arrastar maximizado.
- Removidos dados simulados de disco/processos e substituídos por medições reais do sistema.
- Corrigida leitura de configurações de energia no Windows em português substituindo o parser textual do `powercfg` por chamadas diretas à `powrprof.dll`.

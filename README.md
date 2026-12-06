# Dota 2 Sync

Copia as configurações do Dota 2 (teclas, vídeo, opções) de uma conta Steam para outra no mesmo computador. Serve para deixar uma conta nova igual à que você já configurou.

![Tela do Dota 2 Sync](docs/tela.png)

<sub>As contas da imagem são inventadas.</sub>

## Baixar

| Versão | Para quem | Download |
|---|---|---|
| **Instalador** | quer atalho no menu Iniciar | [Dota2Sync-Instalador.exe](https://github.com/romulando/dota2-sync/releases/latest/download/Dota2Sync-Instalador.exe) |
| **Portátil** | quer só extrair e abrir | [Dota2Sync-Portatil.zip](https://github.com/romulando/dota2-sync/releases/latest/download/Dota2Sync-Portatil.zip) |

Requer Windows 10 ou 11. Não precisa instalar mais nada.

Na versão portátil, extraia o zip em uma pasta sua (Documentos, por exemplo). Não use `Arquivos de Programas`, porque o app precisa gravar ao lado do exe.

## Aviso do Windows (SmartScreen)

O programa não tem assinatura digital, então na primeira vez o Windows pode mostrar a tela azul abaixo. Isso vale para o instalador e para o `Dota2Sync.exe` da versão portátil. Só continue se você baixou o arquivo desta página.

**1.** Clique em **Mais informações**.

<img src="docs/smartscreen-1.png" width="420" alt="Ilustração do SmartScreen com o link Mais informações destacado">

**2.** Clique em **Executar assim mesmo**.

<img src="docs/smartscreen-2.png" width="420" alt="Ilustração do SmartScreen com o botão Executar assim mesmo destacado">

O código está todo neste repositório, e se preferir você pode compilar o seu próprio exe.

## Antes de começar

1. As duas contas precisam ter aberto o Dota 2 neste computador pelo menos uma vez.
2. **Feche o Dota 2 e a Steam.**

## Como copiar as configurações

1. Abra o Dota 2 Sync. Ele procura a pasta `Steam\userdata` sozinho. Se não achar, clique em **Procurar...** e selecione a pasta.
2. Em **Copiar de**, escolha a conta que já está configurada (ou a **★ Config base**).
3. Em **Para**, escolha a conta que vai receber.
4. Clique em **Copiar configurações** e confirme.
5. Quando terminar, aparece o aviso abaixo. Abra a Steam e o Dota 2. Se a Steam avisar de conflito com a nuvem, escolha os arquivos **locais**.

<img src="docs/sucesso.png" width="340" alt="Aviso de configurações copiadas">

Antes de copiar, o app faz um backup automático da conta de destino.

São copiadas as pastas `570\local` e `570\remote`. Arquivos com o mesmo nome são substituídos. Arquivos que só existem no destino continuam lá.

O quadro de detalhes, embaixo, mostra o que o app está fazendo. Dá para recolher em **Ocultar detalhes**.

## Favoritar uma config (config base)

Favoritar guarda uma **cópia fixa** das configurações de uma conta, para você usar de modelo nas outras. Ela não muda quando você mexe na conta dentro do jogo.

**1.** Em **Copiar de**, clique em **Favoritar**. Na primeira vez, o botão se chama **Criar base**.

<img src="docs/favoritar-1.png" width="560" alt="Botão Favoritar destacado no cartão Copiar de">

**2.** Clique no cartão da conta e em **Salvar como base**.

<img src="docs/favoritar-2.png" width="420" alt="Escolha da conta em cartões com foto">

A partir daí, o app abre com **★ Config base** já selecionada. Para trocar o favorito, repita os passos. O anterior fica guardado em `backups\dotabaseconfig-antigas`.

### Vai formatar o PC?

Guarde a pasta `dotabaseconfig` em um pendrive, na nuvem ou em outro disco. Depois, coloque essa pasta junto do exe (ou em uma subpasta, até 4 níveis) e abra o app. Não mude o nome da pasta.

## Backup e restauração

- **Fazer backup** (em **Para**) guarda o estado atual da conta.
- **Restaurar...** lista os backups por data e deixa a conta como estava. O estado atual é guardado antes, então dá para desfazer.
- **Abrir backups** abre a pasta onde eles ficam.

Nenhum backup é apagado sozinho.

## Onde ficam os seus dados

Backups e config base ficam **ao lado do exe**:

```
pasta do app\
├── Dota2Sync.exe
├── dotabaseconfig\
└── backups\
```

| Versão | Pasta do app |
|---|---|
| Instalador | `%LOCALAPPDATA%\Programs\Dota2Sync` |
| Portátil | onde você extraiu |

Desinstalar não apaga `backups` nem `dotabaseconfig`.

Essas pastas contêm o nick e o número das suas contas. Não envie para outras pessoas sem necessidade.

## Internet e privacidade

O app não pede senha nem login. O único acesso à internet é ao perfil público em `steamcommunity.com`, para mostrar a foto de cada conta. As fotos ficam guardadas em `%LOCALAPPDATA%\Dota2ConfigCloner`. Nada do seu computador é enviado além do número público da conta nesse pedido.

## Compilar

Em um Windows com .NET Framework 4, rode `build.bat`. O exe sai em `bin\`. Não precisa de Visual Studio.

O instalador é gerado com o [Inno Setup 6](https://jrsoftware.org/isinfo.php) a partir de `installer\setup.iss`.

---

Projeto independente, sem ligação com a Valve. Dota 2 e Steam são marcas da Valve Corporation.

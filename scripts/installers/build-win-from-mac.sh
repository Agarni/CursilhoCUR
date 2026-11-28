#!/bin/bash
# ==============================================
#  MCC CUR - Build Instalador Windows (a partir do macOS/Linux)
#  Usa Docker + Wine + Inno Setup ou gera .zip como fallback
#  Uso: ./build-win-from-mac.sh
# ==============================================

set -e

SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"
ROOT_DIR="$(cd "$SCRIPT_DIR/../.." && pwd)"
PROJECT_DIR="$ROOT_DIR/src/CursilhoCUR"
PUBLISH_DIR="$ROOT_DIR/publish/win-x64"
DIST_DIR="$ROOT_DIR/dist"
CSPROJ="$PROJECT_DIR/CursilhoCUR.csproj"

# Extrair versão do .csproj (AssemblyVersion)
VERSION=$(grep '<AssemblyVersion>' "$CSPROJ" | head -1 | sed 's/.*<AssemblyVersion>\(.*\)<\/AssemblyVersion>.*/\1/' | tr -d ' ')
if [ -z "$VERSION" ]; then
    echo "⚠️  Não foi possível extrair a versão do .csproj. Usando 1.0.0"
    VERSION="1.0.0"
fi

echo "========================================"
echo "  MCC CUR - Build Instalador Windows"
echo "  (Cross-compile a partir do macOS)"
echo "  Versão: $VERSION"
echo "========================================"
echo ""

mkdir -p "$DIST_DIR"

# 1. Publicar para Windows (cross-compile)
echo "[1/3] Publicando aplicacao para Windows (win-x64, self-contained)..."

rm -rf "$PUBLISH_DIR" 2>/dev/null || sudo rm -rf "$PUBLISH_DIR"
dotnet publish "$PROJECT_DIR/CursilhoCUR.csproj" \
    -c Release \
    -r win-x64 \
    --self-contained true \
    -p:PublishSingleFile=true \
    -p:IncludeNativeLibrariesForSelfExtract=true \
    -p:EnableCompressionInSingleFile=true \
    -o "$PUBLISH_DIR"

echo "  OK Publicacao concluida"

# 2. Tentar gerar instalador via Docker (Inno Setup)
echo "[2/3] Gerando instalador..."

INSTALLER_CREATED=false

if command -v docker &> /dev/null && docker info &> /dev/null 2>&1; then
    echo "  -> Docker encontrado. Gerando instalador com Inno Setup..."

    docker run --rm \
        -v "$ROOT_DIR:/work" \
        amake/innosetup \
        /work/scripts/installers/setup-docker.iss \
        /DMyAppVersion="$VERSION" \
        && INSTALLER_CREATED=true || true

    # Corrigir permissoes dos arquivos gerados pelo Docker (roda como root)
    if [ -f "$DIST_DIR/MCC_CUR_Setup_${VERSION}.exe" ]; then
        chmod 644 "$DIST_DIR/MCC_CUR_Setup_${VERSION}.exe" 2>/dev/null || true
    fi

    if [ "$INSTALLER_CREATED" = true ] && [ -f "$DIST_DIR/MCC_CUR_Setup_${VERSION}.exe" ]; then
        echo "  OK Instalador .exe gerado com Inno Setup"
    else
        INSTALLER_CREATED=false
        echo "  AVISO: Falha ao usar Docker/Inno Setup. Gerando .zip..."
    fi
else
    echo "  AVISO: Docker nao disponivel. Gerando .zip..."
    echo "  DICA: Para gerar o instalador .exe, instale o Docker Desktop:"
    echo "     https://www.docker.com/products/docker-desktop/"
fi

# 3. Fallback: gerar .zip
if [ "$INSTALLER_CREATED" = false ]; then
    ZIP_OUTPUT="$DIST_DIR/MCC_CUR_${VERSION}_Windows_x64.zip"
    rm -f "$ZIP_OUTPUT"

    TEMP_DIR="$ROOT_DIR/publish/MCC CUR"
    rm -rf "$TEMP_DIR"
    cp -R "$PUBLISH_DIR" "$TEMP_DIR"

    cd "$ROOT_DIR/publish"
    zip -r -9 "$ZIP_OUTPUT" "MCC CUR"
    cd "$ROOT_DIR"

    rm -rf "$TEMP_DIR"

    echo "  OK Arquivo .zip gerado"
fi

# Resultado
echo ""
echo "[3/3] Concluido!"
echo ""
echo "========================================"

if [ "$INSTALLER_CREATED" = true ]; then
    SIZE=$(du -h "$DIST_DIR/MCC_CUR_Setup_${VERSION}.exe" | cut -f1)
    echo "  OK Instalador Windows gerado!"
    echo "  Arquivo: $DIST_DIR/MCC_CUR_Setup_${VERSION}.exe"
    echo "  Tamanho: $SIZE"
    echo ""
    echo "  Para o usuario: execute o .exe e siga"
    echo "  as instrucoes (Proximo > Proximo > Instalar)"
else
    SIZE=$(du -h "$DIST_DIR/MCC_CUR_${VERSION}_Windows_x64.zip" | cut -f1)
    echo "  OK Pacote Windows gerado (.zip)!"
    echo "  Arquivo: $DIST_DIR/MCC_CUR_${VERSION}_Windows_x64.zip"
    echo "  Tamanho: $SIZE"
    echo ""
    echo "  Instrucoes para o usuario:"
    echo "     1. Extraia o arquivo .zip"
    echo "     2. Execute CursilhoCUR.exe"
    echo "     3. Se o SmartScreen bloquear, clique em"
    echo "        'Mais informacoes' > 'Executar assim mesmo'"
fi

echo "========================================"


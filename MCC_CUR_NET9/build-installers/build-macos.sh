#!/bin/bash
# ==============================================
#  MCC CUR - Build Instalador macOS (.dmg)
#  Uso: ./build-macos.sh [arm64|x64|universal]
# ==============================================

set -e

ARCH="${1:-arm64}"
SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"
ROOT_DIR="$(dirname "$SCRIPT_DIR")"
PROJECT_DIR="$ROOT_DIR/MCC_CUR_NET9"
CSPROJ="$PROJECT_DIR/MCC_CUR_NET9.csproj"
APP_NAME="MCC CUR"
IDENTIFIER="com.mcc.cur"
TFM="net10.0"

# Extrair versão do .csproj (AssemblyVersion)
VERSION=$(grep '<AssemblyVersion>' "$CSPROJ" | head -1 | sed 's/.*<AssemblyVersion>\(.*\)<\/AssemblyVersion>.*/\1/' | tr -d ' ')
if [ -z "$VERSION" ]; then
    echo "⚠️  Não foi possível extrair a versão do .csproj. Usando 1.0.0"
    VERSION="1.0.0"
fi

APP_BUNDLE="$ROOT_DIR/dist/$APP_NAME.app"
DMG_OUTPUT="$ROOT_DIR/dist/MCC_CUR_Setup_${VERSION}_macOS_${ARCH}.dmg"

echo "========================================"
echo "  MCC CUR - Build Instalador macOS"
echo "  Arquitetura: $ARCH"
echo "  Versão: $VERSION"
echo "========================================"
echo ""

# Criar diretório de saída
mkdir -p "$ROOT_DIR/dist"
mkdir -p "$ROOT_DIR/publish"

# 1. Publicar aplicação (self-contained)
echo "[1/4] Publicando aplicação (self-contained, osx-$ARCH)..."

if [ "$ARCH" = "universal" ]; then
    echo "  → Publicando arm64..."
    dotnet publish "$PROJECT_DIR/MCC_CUR_NET9.csproj" \
        -c Release \
        -r osx-arm64 \
        --self-contained true \
        -o "$ROOT_DIR/publish/osx-arm64"

    echo "  → Publicando x64..."
    dotnet publish "$PROJECT_DIR/MCC_CUR_NET9.csproj" \
        -c Release \
        -r osx-x64 \
        --self-contained true \
        -o "$ROOT_DIR/publish/osx-x64"

    PUBLISH_DIR="$ROOT_DIR/publish/osx-arm64"
    echo "  ⚠️  Universal binary: usando arm64 como base (lipo manual necessário para binário universal real)"
else
    dotnet publish "$PROJECT_DIR/MCC_CUR_NET9.csproj" \
        -c Release \
        -r "osx-$ARCH" \
        --self-contained true \
        -o "$ROOT_DIR/publish/osx-$ARCH"

    PUBLISH_DIR="$ROOT_DIR/publish/osx-$ARCH"
fi

echo "  ✅ Publicação concluída"

# 2. Criar bundle .app
echo "[2/4] Criando bundle $APP_NAME.app..."

rm -rf "$APP_BUNDLE"
mkdir -p "$APP_BUNDLE/Contents/MacOS"
mkdir -p "$APP_BUNDLE/Contents/Resources"

# Copiar binários publicados
cp -R "$PUBLISH_DIR/"* "$APP_BUNDLE/Contents/MacOS/"

# Copiar ícone
cp "$PROJECT_DIR/Assets/AppIcon.icns" "$APP_BUNDLE/Contents/Resources/AppIcon.icns"

# Criar Info.plist
cat > "$APP_BUNDLE/Contents/Info.plist" << PLIST
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0">
<dict>
    <key>CFBundleName</key>
    <string>MCC CUR</string>
    <key>CFBundleDisplayName</key>
    <string>MCC CUR - Cursilhos de Cristandade</string>
    <key>CFBundleIdentifier</key>
    <string>${IDENTIFIER}</string>
    <key>CFBundleVersion</key>
    <string>${VERSION}</string>
    <key>CFBundleShortVersionString</key>
    <string>${VERSION}</string>
    <key>CFBundlePackageType</key>
    <string>APPL</string>
    <key>CFBundleExecutable</key>
    <string>MCC_CUR_NET9</string>
    <key>CFBundleIconFile</key>
    <string>AppIcon</string>
    <key>LSMinimumSystemVersion</key>
    <string>11.0</string>
    <key>NSHighResolutionCapable</key>
    <true/>
    <key>NSHumanReadableCopyright</key>
    <string>MCC - Uso livre para a comunidade</string>
    <key>LSApplicationCategoryType</key>
    <string>public.app-category.utilities</string>
</dict>
</plist>
PLIST

# Tornar executável
chmod +x "$APP_BUNDLE/Contents/MacOS/MCC_CUR_NET9"

echo "  ✅ Bundle criado"

# 3. Gerar DMG
echo "[3/4] Gerando DMG..."

# Remove DMG anterior
rm -f "$DMG_OUTPUT"

# Verifica se create-dmg está instalado
if command -v create-dmg &> /dev/null; then
    create-dmg \
        --volname "MCC CUR" \
        --volicon "$PROJECT_DIR/Assets/AppIcon.icns" \
        --window-pos 200 120 \
        --window-size 600 400 \
        --icon-size 100 \
        --icon "MCC CUR.app" 150 190 \
        --hide-extension "MCC CUR.app" \
        --app-drop-link 450 190 \
        --no-internet-enable \
        "$DMG_OUTPUT" \
        "$APP_BUNDLE"
else
    echo "  ⚠️  create-dmg não encontrado. Criando DMG simples..."
    echo "  💡 Para DMG com visual profissional: brew install create-dmg"
    
    # DMG simples usando hdiutil
    TEMP_DMG="$ROOT_DIR/dist/temp_mcc.dmg"
    MOUNT_DIR="/tmp/mcc_dmg_mount"
    
    # Criar DMG temporário
    hdiutil create -size 300m -fs HFS+ -volname "MCC CUR" "$TEMP_DMG" -ov
    
    # Montar
    hdiutil attach "$TEMP_DMG" -mountpoint "$MOUNT_DIR"
    
    # Copiar app
    cp -R "$APP_BUNDLE" "$MOUNT_DIR/"
    
    # Criar link simbólico para Applications
    ln -s /Applications "$MOUNT_DIR/Applications"
    
    # Desmontar
    hdiutil detach "$MOUNT_DIR"
    
    # Converter para DMG comprimido
    hdiutil convert "$TEMP_DMG" -format UDZO -o "$DMG_OUTPUT"
    
    # Limpar temporário
    rm -f "$TEMP_DMG"
fi

echo "  ✅ DMG criado"

# 4. Informações finais
echo ""
echo "[4/4] Concluído!"
echo ""
DMG_SIZE=$(du -h "$DMG_OUTPUT" | cut -f1)
echo "========================================"
echo "  ✅ Instalador gerado com sucesso!"
echo "  📁 Arquivo: $DMG_OUTPUT"
echo "  📦 Tamanho: $DMG_SIZE"
echo "========================================"
echo ""
echo "📋 Instruções para o usuário:"
echo "  1. Abra o arquivo .dmg"
echo "  2. Arraste 'MCC CUR' para a pasta 'Applications'"
echo "  3. Na primeira execução, clique com o botão direito"
echo "     no app → 'Abrir' para autorizar"


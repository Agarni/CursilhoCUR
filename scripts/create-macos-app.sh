#!/bin/bash
# Script para criar um bundle .app macOS com ícone no Dock
# Uso: ./create-macos-app.sh [debug|release]

set -e

CONFIG="${1:-Debug}"
PROJECT_DIR="$(cd "$(dirname "$0")/../src/CursilhoCUR" && pwd)"
OUTPUT_DIR="$(cd "$(dirname "$0")/.." && pwd)"
APP_NAME="MCC CUR"
APP_BUNDLE="$OUTPUT_DIR/$APP_NAME.app"
IDENTIFIER="com.mcc.cur"
TFM=$(dotnet msbuild "$PROJECT_DIR/CursilhoCUR.csproj" -nologo -getProperty:TargetFramework)
if [ -z "$TFM" ]; then
    echo "Não foi possível identificar o framework do projeto."
    exit 1
fi

echo "🔨 Compilando projeto ($CONFIG)..."
dotnet build "$PROJECT_DIR/CursilhoCUR.csproj" -c "$CONFIG"

echo "📦 Criando bundle $APP_NAME.app..."

# Limpa bundle anterior
rm -rf "$APP_BUNDLE"

# Cria estrutura do .app
mkdir -p "$APP_BUNDLE/Contents/MacOS"
mkdir -p "$APP_BUNDLE/Contents/Resources"

# Copia o ícone
cp "$PROJECT_DIR/Assets/AppIcon.icns" "$APP_BUNDLE/Contents/Resources/AppIcon.icns"

# Cria Info.plist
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
    <string>$IDENTIFIER</string>
    <key>CFBundleVersion</key>
    <string>1.0.0</string>
    <key>CFBundleShortVersionString</key>
    <string>1.0.0</string>
    <key>CFBundlePackageType</key>
    <string>APPL</string>
    <key>CFBundleExecutable</key>
    <string>CursilhoCUR</string>
    <key>CFBundleIconFile</key>
    <string>AppIcon</string>
    <key>LSMinimumSystemVersion</key>
    <string>15.0</string>
    <key>NSHighResolutionCapable</key>
    <true/>
    <key>NSHumanReadableCopyright</key>
    <string>Movimento de Cursilhos de Cristandade</string>
</dict>
</plist>
PLIST

# Copia os binários compilados
BUILD_OUTPUT="$PROJECT_DIR/bin/$CONFIG/$TFM"
if [ -d "$BUILD_OUTPUT" ]; then
    cp -R "$BUILD_OUTPUT/"* "$APP_BUNDLE/Contents/MacOS/"
else
    echo "❌ Diretório de build não encontrado: $BUILD_OUTPUT"
    exit 1
fi

# Torna o executável, executável
chmod +x "$APP_BUNDLE/Contents/MacOS/CursilhoCUR"

echo "✅ Bundle criado com sucesso: $APP_BUNDLE"
echo ""
echo "Para executar:"
echo "  open \"$APP_BUNDLE\""
echo ""
echo "O ícone do MCC CUR agora aparecerá no Dock!"


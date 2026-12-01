#!/bin/bash
# luban 生成:LayaBox 客户端 JSON 数据 + TypeScript 代码(typescript-json 目标)。
# 数据 → assets/resources/config/(运行时 Laya.loader 加载)
# 代码 → hotfix/Config/Generate/schema.ts(业务层 TablesComponent)
# 用法:cd Config && ./gen-laya-json.sh

set -e

dotnet ./Tools/Luban.dll --target client --dataTarget json --codeTarget typescript-json \
    --xargs outputDataDir=../LayaBox/assets/resources/config \
    --xargs outputCodeDir=../LayaBox/hotfix/Config/Generate \
    --xargs tableImporter.name=gameframex \
    -x l10n.provider=gameframex \
    -x l10n.textFile.keyFieldName=key \
    -x l10n.textFile.path=./Excels/Local/ \
    --conf ./Luban.conf

echo "LayaBox config generated: assets/resources/config/*.json + hotfix/Config/Generate/schema.ts"

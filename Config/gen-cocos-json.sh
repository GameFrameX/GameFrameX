#!/bin/bash

# luban 生成:Cocos Creator 客户端(TS 代码目标 + JSON 数据)。
# 代码 → CocosCreator/assets/hotfix/config/luban;数据 → CocosCreator/assets/Bundles/builtin/config

dotnet ./Tools/Luban.dll \
    --target client \
    --dataTarget json \
    --codeTarget typescript-json \
    --xargs outputDataDir=../CocosCreator/assets/Bundles/builtin/config \
    --xargs outputCodeDir=../CocosCreator/assets/hotfix/config/luban \
    --xargs tableImporter.name=gameframex \
    -x l10n.provider=gameframex \
    -x l10n.textFile.keyFieldName=key \
    -x l10n.textFile.path=./Excels/Local/ \
    --conf ./Luban.conf

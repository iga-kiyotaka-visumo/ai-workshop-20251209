# CLAUDE.md

このプロジェクトは Vue 3 + TypeScript で構築されている。  
以下のコーディング規約に従ってコードを生成・修正すること。

---

## import 順序

import は以下の順序でグループ化し、各グループはコメントで区切る、

```typescript
// vue関連
import { ref, computed, onMounted } from "vue";

// components
import BaseButton from "@/components/BaseButton.vue";

// composables
import { useModal } from "@/composables/useModal";

// utils & constants & stores
import { formatDate } from "@/utils/date";
import { MAIN_PREFIX } from "@/constants";

// types
import type { ModalSize } from "@/types/modal";

// 外部ライブラリ
import { ElOverlay } from "element-plus";
```

| 順番 | カテゴリ                   | 例                                  |
| ---- | -------------------------- | ----------------------------------- |
| 1    | vue 関連                   | `ref`, `computed`, `onMounted` など |
| 2    | components                 | 自作コンポーネント                  |
| 3    | composables                | `useXxx` 関数                       |
| 4    | utils & constants & stores | ユーティリティ関数、固定値, ストア  |
| 5    | types                      | 型定義（`import type`）             |
| 6    | 外部ライブラリ             | `element-plus` など                 |

---

## script 内の記述順序

`<script setup>`内はコメントブロックで区切り、以下の順序で記述する。

```typescript
<script setup lang="ts">
  // === importセクション === /*
  ---------------------------------------------------- 初期処理
  ---------------------------------------------------- */ // Props, Emits定義 /*
  ---------------------------------------------------- ライフサイクルフック
  ---------------------------------------------------- */ // onMounted,
  onBeforeUnmount など /* ----------------------------------------------------
  各定義関連 ---------------------------------------------------- */ //
  変数定義, ref定義, composable使用 など /*
  ---------------------------------------------------- 主処理
  ---------------------------------------------------- */ // 処理関連定義 /*
  ---------------------------------------------------- defineExpose
  ---------------------------------------------------- */ // 外部公開
</script>
```

| 順番 | セクション           | 内容                                     |
| ---- | -------------------- | ---------------------------------------- |
| 1    | 初期処理             | Props, Emits 定義                        |
| 2    | ライフサイクルフック | `onMounted`, `onBeforeUnmount` など      |
| 3    | 各定義関連           | 変数定義, ref 定義, composable 使用 など |
| 4    | 主処理               | 処理関連定義                             |
| 5    | defineExpose         | 外部公開（最後）                         |

---

## template 内のコンポーネント命名規則

| 種類               | ケース     | 例                            |
| ------------------ | ---------- | ----------------------------- |
| 自作コンポーネント | PascalCase | `<BaseButton>`, `<IconClose>` |
| 外部ライブラリ     | kebab-case | `<el-overlay>`, `<el-button>` |

```vue
<template>
  <!-- 外部ライブラリ: kebab-case -->
  <el-overlay v-if="isVisible">
    <!-- 自作コンポーネント: PascalCase -->
    <BaseButton @click="handleConfirm">確認</BaseButton>
  </el-overlay>
</template>
```

---

## 属性の記述順序

要素の属性は以下の順序で記述。

```vue
<li
  v-for="item in items"
  :key="item.id"
  ref="itemRef"
  class="static-class"
  :class="dynamicClass"
  style="color: red"
  :style="dynamicStyle"
  :data-id="item.id"
  :disabled="item.disabled"
  @click="handleClick"
>
```

| 順番 | 属性タイプ          | 例                                   |
| ---- | ------------------- | ------------------------------------ |
| 1    | v-系ディレクティブ  | `v-if`, `v-show`, `v-for`, `v-model` |
| 2    | key（v-for 使用時） | `:key="item.id"`                     |
| 3    | ref                 | `ref="elementRef"`                   |
| 4    | class, style        | `class`, `:class`, `style`, `:style` |
| 5    | props（v-bind）     | `:prop="value"`                      |
| 6    | emit（v-on）        | `@event="handler"`                   |

**参考事項**

- `class`と`:class`が両方存在する場合は、下記のように`:class`でまとめる。

```vue
<div
  :class="[
    'sample-code',
    {
      'sample-code--visible': props.isVisible,
    },
  ]"
>
</div>
```

- 子コンポーネントで発生したイベントは、ハンドラ関数を通さずインラインで親コンポーネントに emit することも可能。

```vue
<ProductList @product-select="emit('productSelect', $event)">
</ProductList>
```

---

## クラス名の prefix 規則

ハードコーディングによるタイポを防ぐため、クラス名の先頭には`PREFIX定数`を使用する

```typescript
// constants から MAIN_PREFIX をインポート
import { MAIN_PREFIX } from '@/constants'

// 単一クラス
<div :class="`${MAIN_PREFIX}-modal-header`">

// 複数クラス（computed使用）
const modalClass = computed(() => [
  `${MAIN_PREFIX}-modal-container`,
  `${MAIN_PREFIX}-modal-container--${props.size}`
])

// 条件付きクラス
<li :class="[
  `${MAIN_PREFIX}-item-list-item`,
  { [`${MAIN_PREFIX}-item-list-item--disabled`]: item.disabled }
]">
```

---

## 型定義

型は別ファイルに分離し、`import type`で使用する。
ただし、対象ファイル内でのみ使用する型の場合は、別途 type ファイルを作成せず、同ファイル内に定義することも可能。

```typescript
import type { ModalSize, ModalType } from "@/types/modal";
import type { ListItem } from "@/types/dataTypes";
```

---

## 追加事項

- script は `<script setup lang="ts">` を使用すること
- style は `<style lang="sass" scoped>` を使用すること
- Props/Emits は`interface`で型定義すること
- `withDefaults`でデフォルト値を設定すること
  (デフォルト値が必要な場合のみ。その他は`const props = defineProps<Props>();`で定義)
- 全てのステートメントの末尾にはセミコロン（`;`）を付けること
- `defineExpose`は script 最後に配置すること
- 外部ライブラリと自作コンポーネントの命名規則を厳守すること

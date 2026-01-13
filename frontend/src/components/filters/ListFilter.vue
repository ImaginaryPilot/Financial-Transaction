<template>
  <div class="filter-group">
    <label :for="`filter-${fieldName}`">{{ label }}</label>
    <select
      :id="`filter-${fieldName}`"
      :value="modelValue ?? ''"
      @change="handleChange"
    >
      <option :value="''">{{ nullLabel }}</option>
      <option v-for="item in items" :key="item" :value="item">
        {{ formatItem(item) }}
      </option>
    </select>
  </div>
</template>

<script setup lang="ts" generic="T extends string | number">
import { computed } from 'vue'

interface Props {
  label: string
  fieldName: string
  modelValue: T | null
  items: T[]
  nullLabel?: string
  formatter?: (item: T) => string
}

const props = withDefaults(defineProps<Props>(), {
  nullLabel: 'Any',
})

const formatItem = (item: T): string => {
  return props.formatter ? props.formatter(item) : String(item)
}

const handleChange = (event: Event): void => {
  const target = event.target as HTMLSelectElement
  const value = target.value
  if (value === '') {
    emit('update:modelValue', null)
  } else {
    emit('update:modelValue', Number(value) as T)
  }
}

const emit = defineEmits<{
  'update:modelValue': [value: T | null]
}>()
</script>

<style scoped>
.filter-group {
  display: flex;
  flex-direction: column;
  gap: 6px;
}

.filter-group label {
  font-weight: 600;
  color: #555;
  font-size: 13px;
}

.filter-group select {
  padding: 8px 12px;
  border: 1px solid #ddd;
  border-radius: 4px;
  font-size: 14px;
  font-family: inherit;
  transition: border-color 0.2s ease;
}

.filter-group select:focus {
  outline: none;
  border-color: #4a90e2;
  box-shadow: 0 0 0 2px rgba(74, 144, 226, 0.1);
}
</style>

<template>
  <div class="filter-group">
    <label :for="`filter-${fieldName}`">{{ label }}</label>
    <select
      :id="`filter-${fieldName}`"
      :value="modelValue"
      @change="$emit('update:modelValue', $event.target.value === 'null' ? null : ($event.target.value === '' ? '' : (isNumber ? Number($event.target.value) : $event.target.value)))"
    >
      <option v-if="nullLabel !== undefined && nullLabel !== null" :value="nullValue">{{ nullLabel }}</option>
      <option v-for="(label, value) in options" :key="value" :value="value">
        {{ label }}
      </option>
    </select>
  </div>
</template>

<script setup lang="ts">
withDefaults(
  defineProps<{
    label: string
    fieldName: string
    modelValue: string | number | boolean | null
    options: Record<string | number | boolean, string>
    nullLabel?: string
    nullValue?: string | number | null
    isNumber?: boolean
  }>(),
  {
    isNumber: false,
  }
)

defineEmits<{
  'update:modelValue': [value: string | number | boolean | null]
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

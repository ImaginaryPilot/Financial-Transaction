<template>
  <div class="filter-group">
    <label :for="`filter-${fieldName}`">{{ label }}</label>
    <input
      :id="`filter-${fieldName}`"
      :value="modelValue"
      :type="inputType"
      :placeholder="placeholder"
      :min="min"
      :max="max"
      @input="$emit('update:modelValue', $event.target.value)"
    />
  </div>
</template>

<script setup lang="ts">
defineProps<{
  label: string
  fieldName: string
  modelValue: string | number
  inputType?: 'text' | 'number' | 'email' | 'date'
  placeholder?: string
  min?: number | string
  max?: number | string
}>()

defineEmits<{
  'update:modelValue': [value: string | number]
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

.filter-group input {
  padding: 8px 12px;
  border: 1px solid #ddd;
  border-radius: 4px;
  font-size: 14px;
  font-family: inherit;
  transition: border-color 0.2s ease;
}

.filter-group input:focus {
  outline: none;
  border-color: #4a90e2;
  box-shadow: 0 0 0 2px rgba(74, 144, 226, 0.1);
}
</style>

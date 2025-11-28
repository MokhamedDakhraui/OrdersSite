<script setup lang="ts">
import CreateOrderForm from '@/components/CreateOrderForm.vue'
import { mdiPackage } from '@mdi/js'
import { ref } from 'vue'

const dialog = ref(false)
</script>

<template>
  <div class="home fill-height d-flex justify-center align-center">
    <h1>Welcome</h1>
  </div>

  <v-row justify="center">
    <v-dialog v-model="dialog" max-width="600px">
      <template v-slot:activator="{ props }">
        <v-btn style="margin-top: 1rem" rounded color="light-blue" dark v-bind="props">
          <v-icon left :icon="mdiPackage"></v-icon>
          Order now
        </v-btn>
      </template>

      <CreateOrderForm @close="dialog = false" />
    </v-dialog>
  </v-row>
</template>

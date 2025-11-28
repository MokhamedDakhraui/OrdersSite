<script lang="ts" setup>
  import { useOrderCreateStore } from '@/stores/orderCreate'
  import { ref } from 'vue'
  import PhotoUploader from './PhotoUploader.vue'
  import { courses } from '@/domain/order'

  const orderStore = useOrderCreateStore()
  const dateMenu = ref(false)

  const emit = defineEmits(['close'])

  async function createOrder() {
    await orderStore.create()
    emit('close')
  }
</script>

<template>
  <v-card>
    <form @submit.prevent="createOrder">
      <v-card-title>
        <span class="headline">Order Course</span>
      </v-card-title>
      <v-card-text>
        <v-container>
          <v-row>
            <v-col cols="12">
              <PhotoUploader v-model="orderStore.photo" />
            </v-col>
          </v-row>
          <v-row>
            <v-col cols="12">
              <v-text-field required label="Name" v-model="orderStore.name"></v-text-field>
            </v-col>
            <v-col cols="12">
              <v-text-field required
                            label="E-mail"
                            type="email"
                            v-model="orderStore.email"></v-text-field>
            </v-col>
            <v-col cols="12">
              <v-menu v-model="dateMenu"
                      :close-on-content-click="false"
                      transition="scale-transition"
                      offset-y>
                <template #activator="{ props }">
                  <v-text-field :model-value="orderStore.formattedDateOfBirth"
                                label="Date of Birth"
                                readonly
                                required
                                v-bind="props" />
                </template>

                <v-date-picker v-model="orderStore.dateOfBirth"
                               @update:model-value="dateMenu = false" />
              </v-menu>
            </v-col>
            <v-col cols="12">
              <v-select label="Courses"
                        v-model="orderStore.courses"
                        :items="courses"
                        item-title="title"
                        item-value="id"
                        :multiple="true"
                        placeholder="Select courses you want to order">
              </v-select>
            </v-col>
          </v-row>
        </v-container>
      </v-card-text>
      <v-card-actions>
        <v-btn color="blue darken-1" text type="submit">Save</v-btn>
      </v-card-actions>
    </form>
  </v-card>
</template>

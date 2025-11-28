import { createOrder } from "@/api/orders-service";
import type { OrderContent } from "@/domain/order";
import { toFormattedDate } from "@/utils";
import { acceptHMRUpdate, defineStore } from "pinia";

interface OrderCreateState extends Partial<OrderContent> {
  photo: string,
  attachments: string[]
}

export const useOrderCreateStore = defineStore('order', {
  state: (): OrderCreateState => ({
    name: '',
    email: '',
    dateOfBirth: undefined,
    photo: '',
    attachments: [],
    courses: [],
  }),
  getters: {
    formattedDateOfBirth({ dateOfBirth }) {
      return toFormattedDate(dateOfBirth)
    }
  },
  actions: {
    async create() {
      if (!this.name?.trim()) throw new Error('Name is required');
      if (!this.email?.trim()) throw new Error('E-mail is required');
      if (!this.dateOfBirth) throw new Error('Date of birth is required');
      if (!this.courses?.length) throw new Error('Choose at least one course');

      const files = [...this.attachments];
      if (this.photo) {
        files.push(this.photo);
      }

      const { status } = await createOrder({
        content: {
          name: this.name,
          email: this.email,
          dateOfBirth: this.dateOfBirth,
          courses: this.courses,
          photo: this.photo,
        },
        files,
      });

      if (status === 201) {
        this.$reset()
      } else {
        throw new Error('Unable to create order')
      }
    }
  }
})

import.meta.hot?.accept(acceptHMRUpdate(useOrderCreateStore, import.meta.hot))

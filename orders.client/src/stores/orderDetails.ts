import { getDownloadFileUrl } from "@/api/files-service";
import type { OrderContent } from "@/domain/order";
import { getOrderDetails } from "@/api/orders-service";
import { toFormattedDate, toFormattedDateTime } from "@/utils";
import { acceptHMRUpdate, defineStore } from "pinia";

interface OrderDeatilsState extends OrderContent {
  id: string,
  loading: boolean,
  error?: string,
  photo: string,
  attachments: { [id: string]: string },
  createdAt: Date,
}

export const useOrderDetailsStore = defineStore('order', {
  state: (): OrderDeatilsState => ({
    loading: false,
    id: '',
    name: '',
    email: '',
    dateOfBirth: new Date(Date.now()),
    photo: '',
    attachments: {},
    courses: [],
    createdAt: new Date(Date.now()),
  }),
  getters: {
    photoDownloadUrl(state) {
      return getDownloadFileUrl(state.photo);
    },
    formattedDateOfBirth(state) {
      return toFormattedDate(state.dateOfBirth);
    },
    formattedCreatedAt(state) {
      return toFormattedDateTime(state.createdAt);
    },
  },
  actions: {
    async load(id: string) {
      this.loading = true;

      try {
        const { data, status } = await getOrderDetails(id);

        if (!data || status !== 200) {
          throw new Error(`Unable to load details for order ${id}`);
        }

        const { photo, name, email, dateOfBirth, courses } = data.content;
        this.id = data.id;
        this.photo = photo;
        this.name = name;
        this.email = email;
        this.dateOfBirth = dateOfBirth;
        this.courses = courses;
        this.createdAt = data.createdAt;
        this.attachments = data.files;
      } catch (err) {
        this.error = (err as Error).message;
      } finally {
        this.loading = false;
      }
    },
  }
})

import.meta.hot?.accept(acceptHMRUpdate(useOrderDetailsStore, import.meta.hot))

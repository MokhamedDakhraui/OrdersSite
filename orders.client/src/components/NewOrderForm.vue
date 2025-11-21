<template>
    <form @submit.prevent="submitOrder">
        <div>
            <label for="name">Name:</label>
            <input id="name" type="text" v-model="order.name">
        </div>

        <div>
            <label for="date-of-birth">Date of birth:</label>
            <input id="date-of-birth" type="date" v-model="order.dateOfBirth">
        </div>

        <div>
            <label for="is-receipt-needed">Send receipt:</label>
            <input id="is-receipt-needed" type="checkbox" v-model="order.isReceiptNeeded">

            <template v-if="order.isReceiptNeeded">
                <label for="email">E-mail:</label>
                <input id="email" type="email" v-model="order.email">
            </template>
        </div>

        <div>
            <label for="">Course:</label>
            <select id="" v-model="order.courseType">
                <option v-for="(description, value) in courseDescriptions"
                        :key="value"
                        :value="value">
                    {{ description }}
                </option>
            </select>
        </div>

        <div>
            <label for="course-duration">Course duration:</label>
            <input id="course-duration" type="number" v-model="order.courseDuration">
        </div>

        <div>
            <label for="payment-method">Payment method:</label>
            <input id="payment-method" type="radio" v-model="order.paymentMethod">
        </div>

        <div>
            <input type="file" multiple @change="onFilesSelected">
        </div>

        <button :disabled="isSubmitting">
            {{ isSubmitting ? 'Submitting...' : 'Submit' }}
        </button>
    </form>
</template>

<script startup lang="ts">
import {defineComponent} from "vue";

enum CourseType {
    JS,
    CSharp,
    CPlusPlus
}

const courseDescriptions: Record<CourseType, string> = {
    [CourseType.JS]: 'JavaScript',
    [CourseType.CSharp]: 'C#',
    [CourseType.CPlusPlus]: 'C++',
}

enum PaymentMethod {
    BankCard,
    Cash,
}

const paymentMethods: Record<PaymentMethod, string> = {
    [PaymentMethod.BankCard]: 'Card',
    [PaymentMethod.Cash]: 'Cash',
}

interface CreateOrderModel {
    name: string,
    dateOfBirth: number,
    email: string,
    courseType: CourseType,
    courseDuration: number,
    paymentMethod: PaymentMethod,
    isReceiptNeeded: boolean,
}

type Data = {
    isSubmitting: boolean,
    courseDescriptions: Record<CourseType, string>,
    paymentMethods: Record<PaymentMethod, string>,
    order: CreateOrderModel,
}

function getEmptyModel(): CreateOrderModel {
    return {
        name: '',
        dateOfBirth: 0,
        email: '',
        courseType: CourseType.JS,
        courseDuration: 1,
        paymentMethod: PaymentMethod.BankCard,
        isReceiptNeeded: false,
    };
}

export default defineComponent({
    data(): Data {
        return {
            isSubmitting: false,
            courseDescriptions,
            paymentMethods,
            order: getEmptyModel()
        };
    },

    methods: {
        async submitOrder() {
            this.isSubmitting = true;

            try {
                const response = await fetch('order', {method: 'POST'});

                

                alert('Submitted order');

                this.order = getEmptyModel();
            } finally {
                this.isSubmitting = false;
            }
        }
    }
});
</script>

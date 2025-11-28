export enum Course {
  JS,
  CPP,
  CSHARP
};

export const courses: { id: Course, title: string }[] = [
  { id: Course.JS, title: 'JavaScript', },
  { id: Course.CPP, title: 'C++', },
  { id: Course.CSHARP, title: 'C#' }
];

export interface OrderContent {
  name: string,
  email: string,
  dateOfBirth: Date,
  courses: Course[],
  photo: string,
}

export interface Order {
  id: string;
  content: OrderContent;
  createdAt: Date;
  files: { [id: string]: string }
}

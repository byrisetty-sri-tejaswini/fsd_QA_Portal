import { createApi, fetchBaseQuery } from '@reduxjs/toolkit/query/react';
import { UserDTO, UserCreateDTO, UserLoginDTO, ResponseDto, Question, Answer, ApprovalRequestDTO, userUpdateDTO } from '../types';

export const apiSlice = createApi({
  baseQuery: fetchBaseQuery({
    baseUrl: 'http://localhost:5085/api',
    prepareHeaders: (headers) => {
      const token = localStorage.getItem('token');
      if (token) {
        console.log("Setting token in headers:", token);
        headers.set('authorization', `Bearer ${token}`);
      }
      return headers;
    },
  }),
  tagTypes: ['User', 'Question', 'Answer'],
  endpoints: (builder) => ({
    register: builder.mutation<UserDTO, UserCreateDTO>({
      query: (userData) => ({
        url: '/Auth/register',
        method: 'POST',
        body: userData,
      }),

    }),

    login: builder.mutation<ResponseDto, UserLoginDTO>({
      query: (loginData) => ({
        url: '/auth/login',
        method: 'POST',
        body: loginData,
      }),
      invalidatesTags: ['User', 'Question', 'Answer']
    }),

    getUserProfile: builder.query<UserDTO, void>({
      query: () => '/User/profile',
      providesTags: ['User'],
    }),

    getAllUsers: builder.query<UserDTO[], void>({
      query: () => '/User',
      providesTags: ['User'],
    }),

    getQuestions: builder.query<Question[], void>({
      query: () => '/Question/only',
      providesTags: ['Question'],
    }),

    getQuestionById: builder.query<Question, number>({
      query: (id) => `/Question/${id}`,
      providesTags: ['Question'],
    }),

    addQuestion: builder.mutation<Question, { title: string; content: string }>({
      query: (questionData) => ({
        url: '/Question',
        method: 'POST',
        body: questionData,
      }),
      invalidatesTags: ['Question'],
    }),

    updateQuestion: builder.mutation<void, { id: number; title: string; content: string }>({
      query: ({ id, title, content }) => ({
        url: `/Question/${id}`,
        method: 'PUT',
        body: { title, content },
      }),
      invalidatesTags: ['Question'],
    }),

    deleteQuestion: builder.mutation<void, number>({
      query: (id) => ({
        url: `/Question/${id}`,
        method: 'DELETE',
      }),
      invalidatesTags: ['Question'],
    }),

    addAnswer: builder.mutation<Answer, {  content: string, questionId:number}>({
      query: ({content,questionId}) => ({
        url: `/Answer/${questionId}`,
        method: 'POST',
        body: {content},
      }),
      invalidatesTags: ['Question'],
    }),

    endConversation: builder.mutation<void, number>({
      query: (id) => ({
        url: `/Question/${id}/end`,
        method: 'POST',
      }),
      invalidatesTags: ['Question'],
    }),

    // Admin endpoints
    updateAnswer: builder.mutation<void, { id: number; content: string; userId?: number; questionId?: number }>({
      query: ({ id, content, userId, questionId }) => ({
        url: `/Answer/${id}`,
        method: 'PUT',
        body: { content, userId, questionId },
      }),
      invalidatesTags: ['Answer'],
    }),

    deleteAnswer: builder.mutation<void, number>({
      query: (id) => ({
        url: `/Answer/${id}`,
        method: 'DELETE',
      }),
      invalidatesTags: ['Answer'],
    }),

    //approving user post request by admin
    approveUser: builder.mutation<any, number>({
      query: (userId) => ({
        url: `/User/approve/${userId}`,
        method: 'POST',
      }),
      invalidatesTags: ['User'],
    }),

    //user sending post request to admin
    sendPostRequest: builder.mutation<void, void>({
      query: () => ({
        url: '/user/request-post-approval',
        method: 'POST',
      }),
      invalidatesTags: ['User'],
    }),

    //user requesting to get admin access to the admin
    requestAdminApproval: builder.mutation<void, void>({
      query: () => ({
        url: '/approval/request-admin',
        method: 'POST',
      }),
      invalidatesTags: ['User'],
    }),

    //user role requested to admin role all requests are will be there in the admin dashboard
    getPendingRoleRequests: builder.query<ApprovalRequestDTO[], void>({
      query: () => '/approval/pending-role-requests',
      providesTags: ['User'],
    }),

    //admin gets the post approval request in his dashboard
    getUsersForApproval: builder.query<UserDTO[], void>({
      query: () => '/User/approval',
      providesTags: ['User'],
    }),

    approveAdminRequest: builder.mutation<void, number>({
      query: (approvalId) => ({
        url: `/approval/approve-admin/${approvalId}`,
        method: 'POST',
      }),
      invalidatesTags: ['User'],
    }),

    //admin add user
    addUser: builder.mutation<UserDTO, UserCreateDTO>({
      query: (userData) => ({
        url: '/User/adduser',
        method: 'POST',
        body: userData,
      }),
      invalidatesTags: ['User'],
    }),

    //admin updates user
    updateUser : builder.mutation<UserDTO, {id:number, userData:userUpdateDTO}>({
      query:({id,userData}) =>({
        url:`/User/${id}`,
        method: 'PUT',
        body: userData,
      }),
      invalidatesTags:['User'], 
    }),

    //admin deletes user
    deleteUser:builder.mutation<void,number>({
      query: (id) =>({
        url:`/User/${id}`,
        method: 'DELETE'
      }),
      invalidatesTags:['User'],
    }),

    getUserQuestions: builder.query({
      query: (userId: number) => ({
        url: `/User/${userId}/questions`, // Adjust endpoint URL to match your backend (e.g., /api/users/13/questions)
        headers: {
          Authorization: `Bearer ${localStorage.getItem('token')}`, // Assuming token-based auth
        },
      }),
      providesTags: ['Question'], // For caching/invalidation
    }),
    // New: Get answers for a specific user
    getUserAnswers: builder.query({
      query: (userId: number) => ({
        url: `/User/${userId}/answers`, // Adjust endpoint URL to match your backend (e.g., /api/users/13/answers)
        headers: {
          Authorization: `Bearer ${localStorage.getItem('token')}`,
        },
      }),
      providesTags: ['Answer'], // For caching/invalidation
    }),
  }),
});

export const {
  useRegisterMutation,
  useLoginMutation,
  useSendPostRequestMutation,
  useGetUserProfileQuery,
  useGetQuestionsQuery,
  useAddQuestionMutation,
  useGetQuestionByIdQuery,
  useUpdateQuestionMutation,
  useDeleteQuestionMutation,
  useAddAnswerMutation,
  useEndConversationMutation,
  useUpdateAnswerMutation,
  useDeleteAnswerMutation,
  useGetAllUsersQuery,
  useGetUsersForApprovalQuery,
  useApproveUserMutation,
  useRequestAdminApprovalMutation,
  useGetPendingRoleRequestsQuery,
  useApproveAdminRequestMutation,
  useAddUserMutation,
  useUpdateUserMutation,
  useDeleteUserMutation,
  useGetUserQuestionsQuery,
  useGetUserAnswersQuery,
} = apiSlice;
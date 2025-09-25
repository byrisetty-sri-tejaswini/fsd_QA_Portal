export interface UserDTO {
  id: number;
  username: string;
  email: string;
  role: string;
  isApproved: boolean;
  createdAt: string;
}

export interface UserCreateDTO {
  username: string;
  email: string;
  password: string;
  role:string;
}

export interface userUpdateDTO{
  userName?:string;
  email?:string;
  role?:string;
  isApproved?:boolean;
}

export interface UserLoginDTO {
  username: string;
  password: string;
}

export interface ResponseDto {
  token: string;
  role:string;
}

export interface Question{
  id:number;
  title:string;
  content:string;
  userId:number;
  createdAt:string;
  isEnded:boolean;

    username:string;
  
  answers:Answer[];
}

export interface AddQuestionDTO {
  title: string;
  content: string;
}

export interface Answer{
  id: number;
  content: string;
  questionId: number;
  userId: number;
  createdAt: string;
  
    username: string;

}

export interface AddAnswerDTO {
  questionId: number;
  content: string;
}

export interface ApprovalRequestDTO {
  id: number;
  userId: number;
  status: string;
  requestedAt: string;
  user: UserDTO;
}
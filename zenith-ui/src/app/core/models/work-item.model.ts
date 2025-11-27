export interface WorkItemDetails {
  publicId: string;
  title: string;
  description: string | null;
  createdOn: string;
  stateName: string;
  assigneeUserPublicId: string | null;
  assigneeName: string | null;
  creatorName: string;
}

export interface ProjectMember {
  publicId: string;
  fullName: string;
}
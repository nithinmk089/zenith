import { Component, Input, OnInit, OnChanges, SimpleChanges } from '@angular/core';
import { WorkItemService } from '../work-item.service';
import { ProjectMember, WorkItemDetails } from '../../../core/models/work-item.model' ;
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ProjectService } from '../../../core/services/project.service';

@Component({
  selector: 'app-work-item-detail',
  standalone: false,
  templateUrl: './work-item-detail.component.html',
  styleUrl: './work-item-detail.component.scss',
})

export class WorkItemDetailComponent implements OnChanges {
  @Input() workItemId!: string;
  @Input() projectPublicId!: string;

  isLoading = true;
  workItemDetails: WorkItemDetails | undefined;
  projectMembers: ProjectMember[] = [];
  
  isEditingTitle = false;
  isEditingDescription = false;
  detailsForm: FormGroup;

  constructor(
    private workItemService: WorkItemService,
    private projectService: ProjectService,
    private fb: FormBuilder
  ) {
    this.detailsForm = this.fb.group({
      title: ['', Validators.required],
      description: [''],
      assigneeUserPublicId: [null]
    });
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['workItemId'] && this.workItemId) {
      this.loadWorkItemDetails();
    }
    if (changes['projectPublicId'] && this.projectPublicId) {
      this.loadProjectMembers();
    }
  }

  loadWorkItemDetails(): void {
    this.isLoading = true;
    this.workItemService.getDetails(this.workItemId).subscribe(data => {
      this.workItemDetails = data;
      this.detailsForm.patchValue(data);
      this.isLoading = false;
    });
  }

  loadProjectMembers(): void {
    this.projectService.getProjectMembers(this.projectPublicId).subscribe(members => {
      this.projectMembers = members;
    });
  }
  
  saveChanges(): void {
    if (this.detailsForm.invalid) return;

    this.workItemDetails!.title = this.detailsForm.value.title;
    this.workItemDetails!.description = this.detailsForm.value.description;
    const selectedMember = this.projectMembers.find(m => m.publicId === this.detailsForm.value.assigneeUserPublicId);
    this.workItemDetails!.assigneeName = selectedMember?.fullName || null;
    this.workItemDetails!.assigneeUserPublicId = selectedMember?.publicId || null;

    this.isEditingTitle = false;
    this.isEditingDescription = false;
    
    this.workItemService.updateDetails(this.workItemId, this.detailsForm.value).subscribe({
      error: () => this.loadWorkItemDetails()
    });
  }

  cancelEdit(): void {
    this.detailsForm.patchValue(this.workItemDetails!);
    this.isEditingTitle = false;
    this.isEditingDescription = false;
  }
}
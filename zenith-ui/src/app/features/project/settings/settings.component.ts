import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { CdkDragDrop, moveItemInArray } from '@angular/cdk/drag-drop';
import { ProjectService } from '../../../core/services/project.service';
import { WorkflowState, WorkflowStateService } from '../../../core/services/workflow-state.service';

@Component({
  selector: 'app-settings',
  standalone: false,
  templateUrl: './settings.component.html',
  styleUrl: './settings.component.scss',
})

export class SettingsComponent implements OnInit {
  project: any;
  projectForm: FormGroup;
  isLoading = true;
  successMessage: string | null = null;
  projectPublicId: string | null = null;

  states: WorkflowState[] = [];
  newStateName = new FormControl('', [Validators.required]);

  constructor(
    private fb: FormBuilder,
    private projectService: ProjectService,
    private workflowStateService: WorkflowStateService,
    private route: ActivatedRoute
  ) {
    this.projectForm = this.fb.group({
      name: ['', [Validators.required, Validators.minLength(3)]],
      description: ['']
    });
  }

  ngOnInit(): void {
    this.projectPublicId = this.route.parent?.snapshot.paramMap.get('id') || null;
    if (this.projectPublicId) {
      this.projectService.getProjectById(this.projectPublicId).subscribe(data => {
        this.project = data;
        this.projectForm.patchValue(data);
        this.isLoading = false;
      });
      this.loadStates();
    }
  }

  onSubmit(): void {
    if (this.projectForm.invalid || !this.projectPublicId) {
      return;
    }
    this.projectForm.markAsPristine();
    this.projectService.updateProject(this.projectPublicId, this.projectForm.value).subscribe(() => {
      this.successMessage = 'Project details updated successfully!';
      setTimeout(() => this.successMessage = null, 3000);
    });
  }

  loadStates(): void {
    if (this.projectPublicId) {
      this.workflowStateService.getStates(this.projectPublicId).subscribe(data => {
        this.states = data.sort((a, b) => a.order - b.order);
      });
    }
  }

  onAddState(): void {
    if (this.newStateName.invalid || !this.projectPublicId) return;
    const name = this.newStateName.value!;
    this.workflowStateService.createState(this.projectPublicId, name).subscribe(newState => {
      this.states.push(newState);
      this.newStateName.reset();
    });
  }

  onDeleteState(publicId: string): void {
    if (confirm('Are you sure you want to delete this column? This action cannot be undone.')) {
      if (!this.projectPublicId) return;
      this.workflowStateService.deleteState(this.projectPublicId, publicId).subscribe(() => {
        this.states = this.states.filter(s => s.publicId !== publicId);
      });
    }
  }

  onStateDrop(event: CdkDragDrop<WorkflowState[]>): void {
    if (!this.projectPublicId) return;
    
    moveItemInArray(this.states, event.previousIndex, event.currentIndex);

    const orderedIds = this.states.map(s => s.publicId);
    this.workflowStateService.reorderStates(this.projectPublicId, orderedIds).subscribe();
  }
}
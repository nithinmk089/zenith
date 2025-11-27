import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { ProjectService } from '../../../core/services/project.service';
import { WorkItemService } from '../work-item.service';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';

@Component({
  selector: 'app-project-view',
  standalone: false,
  templateUrl: './project-view.component.html',
  styleUrl: './project-view.component.scss'
})

export class ProjectViewComponent implements OnInit {
  project: any;
  isLoading = true;
  isNewItemModalOpen = false;
  newItemForm: FormGroup;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private projectService: ProjectService,
    private workItemService: WorkItemService,
    private fb: FormBuilder
  ) { 
    this.newItemForm = this.fb.group({
      title: ['', Validators.required]
    });
  }

  ngOnInit(): void {
    const projectId = this.route.snapshot.paramMap.get('id');
    if (!projectId) {
      this.router.navigate(['/dashboard']);
      return;
    }
    this.projectService.getProjectById(projectId).subscribe({
      next: (data) => { this.project = data; this.isLoading = false; },
      error: (err) => { this.router.navigate(['/dashboard']); }
    });
  }

  openNewItemModal(): void {
    this.isNewItemModalOpen = true;
  }

  closeNewItemModal(): void {
    this.isNewItemModalOpen = false;
    this.newItemForm.reset();
  }

  onNewItemSubmit(): void {
    if (this.newItemForm.invalid || !this.project) {
      return;
    }
    const title = this.newItemForm.value.title;
    this.workItemService.create(this.project.publicId, title).subscribe(newWorkItem => {
      this.closeNewItemModal();
      window.location.reload(); 
    });
  }
}
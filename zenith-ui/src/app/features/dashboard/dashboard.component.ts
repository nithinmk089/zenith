import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ProjectService } from '../../core/services/project.service';


@Component({
  selector: 'app-dashboard',
  standalone: false,
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss'
})

export class DashboardComponent implements OnInit {
  projects: any[] = [];
  isLoading = true;
  isModalOpen = false;
  createProjectForm: FormGroup;

  constructor(private projectService: ProjectService, private fb: FormBuilder) {
    this.createProjectForm = this.fb.group({
      name: ['', [Validators.required, Validators.minLength(3)]],
      description: ['']
    });
  }

  ngOnInit(): void {
    this.loadProjects();
  }

  loadProjects(): void {
    this.isLoading = true;
    this.projectService.getProjects().subscribe(data => {
      this.projects = data;
      this.isLoading = false;
    });
  }
  
  openModal(): void {
    this.isModalOpen = true;
  }

  closeModal(): void {
    this.isModalOpen = false;
    this.createProjectForm.reset();
  }

  onProjectSubmit(): void {
    if (this.createProjectForm.invalid) {
      return;
    }

    this.projectService.createProject(this.createProjectForm.value).subscribe(newProject => {
      this.projects.unshift(newProject);
      this.closeModal();
    });
  }
}
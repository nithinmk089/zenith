import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ProjectService } from '../../core/services/project.service';
import { TemplateService } from '../../core/services/template.service';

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
   wizardStep = 1;
  createProjectForm: FormGroup;
  templates: any[] = [];

  constructor(private projectService: ProjectService, private fb: FormBuilder, private templateService: TemplateService,) {
    this.createProjectForm = this.fb.group({
      name: ['', [Validators.required, Validators.minLength(3)]],
      description: [''],
      templateId: [null, Validators.required]
    });
  }

  ngOnInit(): void {
    this.loadProjects();
    this.templateService.getTemplates().subscribe(data => {
            this.templates = data;
    });
  }

  nextStep(): void { this.wizardStep = 2; }
  prevStep(): void { this.wizardStep = 1; }

  loadProjects(): void {
    this.isLoading = true;
    this.projectService.getProjects().subscribe(data => {
      this.projects = data;
      this.isLoading = false;
    });
  }

  selectTemplate(id: number): void {
        this.createProjectForm.get('templateId')?.setValue(id);
  }
  
  openModal(): void {
        this.wizardStep = 1; // Reset to first step every time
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
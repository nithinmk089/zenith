import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { ProjectService } from '../../../core/services/project.service';

@Component({
  selector: 'app-project-view',
  standalone: false,
  templateUrl: './project-view.component.html',
  styleUrl: './project-view.component.scss'
})

export class ProjectViewComponent implements OnInit {
  project: any;
  isLoading = true;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private projectService: ProjectService
  ) { }

  ngOnInit(): void {
    const projectId = this.route.snapshot.paramMap.get('id');

    if (!projectId) {
      this.router.navigate(['/dashboard']);
      return;
    }

    this.projectService.getProjectById(projectId).subscribe({
      next: (data) => {
        this.project = data;
        this.isLoading = false;
      },
      error: (err) => {
        console.error('Failed to load project', err);
        this.router.navigate(['/dashboard']);
      }
    });
  }
}
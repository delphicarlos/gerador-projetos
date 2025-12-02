import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators, FormArray } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { ProjectService } from '../../services/project.service';
import { Project } from '../../models/project';

@Component({
  selector: 'app-project-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './project-form.component.html',
  styleUrl: './project-form.component.css'
})
export class ProjectFormComponent implements OnInit {
  projectForm: FormGroup;
  isEditMode = false;
  projectId: string | null = null;

  constructor(
    private fb: FormBuilder,
    private projectService: ProjectService,
    private route: ActivatedRoute,
    private router: Router
  ) {
    this.projectForm = this.fb.group({
      name: ['', Validators.required],
      isSeparated: [false],
      frontendRepo: [''],
      backendRepo: [''],
      gitToken: [''],
      azureDevOpsUrl: [''],
      azureDevOpsProject: [''],
      azureDevOpsToken: [''],
      frontendLanguage: [''],
      backendLanguage: [''],
      databases: this.fb.array([]), // Simple array for now, can be improved
      backendContext: [''],
      frontendContext: ['']
    });
  }

  ngOnInit(): void {
    this.projectId = this.route.snapshot.paramMap.get('id');
    if (this.projectId) {
      this.isEditMode = true;
      this.loadProject(this.projectId);
    }
  }

  loadProject(id: string): void {
    this.projectService.getProject(id).subscribe(project => {
      this.projectForm.patchValue(project);
      // Handle databases array if needed
    });
  }

  onSubmit(): void {
    if (this.projectForm.valid) {
      const project: Project = this.projectForm.value;

      if (this.isEditMode && this.projectId) {
        this.projectService.updateProject(this.projectId, project).subscribe(() => {
          this.router.navigate(['/projects']);
        });
      } else {
        this.projectService.createProject(project).subscribe(() => {
          this.router.navigate(['/projects']);
        });
      }
    }
  }
}

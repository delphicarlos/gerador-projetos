export interface Project {
    id?: string;
    name: string;
    isSeparated: boolean;
    frontendRepo?: string;
    backendRepo?: string;
    gitToken?: string;
    azureDevOpsUrl?: string;
    azureDevOpsProject?: string;
    azureDevOpsToken?: string;
    frontendLanguage?: string;
    backendLanguage?: string;
    databases: string[];
    backendContext?: string;
    frontendContext?: string;
    createdAt?: string;
    updatedAt?: string;
}

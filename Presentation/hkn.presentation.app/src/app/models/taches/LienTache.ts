import { LienTacheCoucheMetier } from "./LienTacheCoucheMetier";
import { LienTacheModule } from "./LienTacheModule";
import { Tache } from "./Tache";

export interface LienTache {
    id: string;
    moduleId: string;
    module: LienTacheModule;
    coucheMetier: LienTacheCoucheMetier;
    coucheMetierId: string;
    tache: Tache;

    creationDate: Date;
    modificationDate: Date;
    suppressionDate: Date | null;
    estSupprime: boolean;
    suppressionToken: string | null;

    creationUserId: string;
    modificationUserId: string;
    suppressionUserId: string | null;
}
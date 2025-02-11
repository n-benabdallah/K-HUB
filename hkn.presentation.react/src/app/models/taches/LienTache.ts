import { LienTacheCoucheMetierEnum } from "./LienTacheCoucheMetierEnum";
import { LienTacheModuleEnum } from "./LienTacheModuleEnum";
import { Tache } from "./Tache";

export interface LienTache {
    id: string;
    moduleId: string;
    module: LienTacheModuleEnum | string;
    coucheMetier: LienTacheCoucheMetierEnum | string;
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
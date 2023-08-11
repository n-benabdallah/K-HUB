import Badge from "../../../controls/badges/Badge";
import AccessLevelBadge from "../../badges/AccessLevelBadge";
import DocumentIcon from "../../../icons/DocumentIcon";
import TextIcon from "../../../icons/TextIcon";
import { INoteDTO } from "../../../models/INoteDTO"
import { getAccessLevelBackgroundColor, getAccessLevelTextColor } from "../../../utils/accessLevelUtils";
import { getSeverityBackgroundColor, getSeverityTextColor } from "../../../utils/severityUtils";
import { SeverityEnum } from "../../../models/SeverityEnum";
import VisibilityIcon from "../../../icons/VisibilityIcon";

interface IProps {
  note: INoteDTO;
}

export default function NoteSummary(props: IProps) {
  const createdAt = new Date(props.note.createdAt);

  return (
    <>
      <span className={`absolute flex items-center justify-center w-6 h-6 ${getAccessLevelBackgroundColor(props.note.accessLevel)} rounded-full -left-3 ring-8 ring-white`}>
        <TextIcon className={`w-2.5 h-2.5 ${getAccessLevelBackgroundColor(props.note.accessLevel)} ${getAccessLevelTextColor(props.note.accessLevel)}`} />
      </span>
        <h3 className="flex items-center mb-1 text-md font-semibold text-gray-900">
          {`${props.note.createdBy.prenom} ${props.note.createdBy.nom} a ajouté la note`} 
          <span className='ml-2'>
            <AccessLevelBadge accessLevel={props.note.accessLevel} />
          </span>
        </h3>
        <time className="block mb-2 text-sm font-normal leading-none text-gray-400 dark:text-gray-500">
          {createdAt.toLocaleString('fr')}
        </time>
        {props.note.severity === SeverityEnum.Information ?
          <p className="mb-4 text-base font-normal text-gray-500 dark:text-gray-400">
            {props.note.text}
          </p>
        :
          <div className={`px-3 py-2 font-normal ${getSeverityTextColor(props.note.severity)} rounded-lg ${getSeverityBackgroundColor(props.note.severity)}`}>
            {props.note.text}
          </div>
        }
    </>
  )
}
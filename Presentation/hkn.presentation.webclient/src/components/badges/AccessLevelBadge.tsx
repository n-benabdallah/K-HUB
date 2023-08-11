import { AccessLevelEnum } from "../../models/AccessLevelEnum";
import { 
  getAccessLevelBackgroundColor, 
  getAccessLevelTextColor, 
  getAccessLevelText 
} from "../../utils/accessLevelUtils";
import Badge from "../../controls/badges/Badge";
import VisibilityIcon from "../../icons/VisibilityIcon";

interface IProps {
  accessLevel: AccessLevelEnum;
}

export default function AccessLevelBadge(props: IProps) {
  const bgColor: string = getAccessLevelBackgroundColor(props.accessLevel);
  const textColor: string = getAccessLevelTextColor(props.accessLevel);
  return (
    <>
      <Badge className={`text-sm font-normal flex flex-row gap-1 items-center ${bgColor} ${textColor}`}>
        {getAccessLevelText(props.accessLevel)}
        <VisibilityIcon className={`w-3 h-3 ${textColor}`} />
      </Badge>
    </>
  )
}
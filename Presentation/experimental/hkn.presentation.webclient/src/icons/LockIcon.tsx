import React from "react";
import { cva, VariantProps } from "class-variance-authority";

const iconStyles = cva(
  'text-gray-800', 
  {
      variants: {
      },
      defaultVariants: {
      }
  }
);

export interface IconProps extends React.SVGAttributes<SVGElement>, VariantProps<typeof iconStyles> { 
}

export const LockIcon = React.forwardRef<SVGSVGElement, IconProps>(({
  className,
  ...props
} : IconProps, ref) => {
  return (
      <>
        <svg ref={ref} className={iconStyles({className})} aria-hidden="true" xmlns="http://www.w3.org/2000/svg" fill="currentColor" viewBox="0 0 16 20" {...props}>
          <path d="M14 7h-1.5V4.5a4.5 4.5 0 1 0-9 0V7H2a2 2 0 0 0-2 2v9a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V9a2 2 0 0 0-2-2Zm-5 8a1 1 0 1 1-2 0v-3a1 1 0 1 1 2 0v3Zm1.5-8h-5V4.5a2.5 2.5 0 1 1 5 0V7Z"/>
        </svg>
      </>
  );
});

export default LockIcon;